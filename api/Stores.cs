
using Microsoft.Azure.Cosmos;
using System.Collections.Concurrent;

namespace Cms.Api;

public class CosmosPostStore : IPostStore
{
    private readonly Container _container;
    public CosmosPostStore(Container container) { _container = container; }

    public async Task<Post?> GetBySlugAsync(string slug)
    {
        var q = _container.GetItemLinqQueryable<Post>(allowSynchronousQueryExecution: true)
                           .Where(p => p.slug == slug)
                           .ToFeedIterator();
        if (q.HasMoreResults)
        {
            foreach (var p in await q.ReadNextAsync()) return p;
        }
        return null;
    }
    public async Task<Post?> GetByIdAsync(string id)
    {
        try { var resp = await _container.ReadItemAsync<Post>(id, new PartitionKey(id)); return resp.Resource; }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { return null; }
    }

    public async Task<IEnumerable<Post>> ListAsync(int skip, int take, bool includeDrafts)
    {
        var sql = includeDrafts ? "SELECT * FROM c ORDER BY c.createdAt DESC" : "SELECT * FROM c WHERE c.published = true ORDER BY c.createdAt DESC";
        var it = _container.GetItemQueryIterator<Post>(new QueryDefinition(sql));
        var list = new List<Post>();
        while (it.HasMoreResults)
        {
            var next = await it.ReadNextAsync(); list.AddRange(next);
            if (list.Count >= skip + take) break;
        }
        return list.Skip(skip).Take(take);
    }

    public async Task<Post> CreateAsync(NewPost p)
    {
        var post = new Post(Guid.NewGuid().ToString("N"), p.slug, p.title, p.excerpt, p.content, p.tags, DateTimeOffset.UtcNow, null, p.published);
        await _container.CreateItemAsync(post, new PartitionKey(post.id));
        return post;
    }

    public async Task<Post?> UpdateAsync(string id, UpdatePost p)
    {
        var existing = await GetByIdAsync(id); if (existing is null) return null;
        var updated = existing with {
            title = p.title ?? existing.title,
            excerpt = p.excerpt ?? existing.excerpt,
            content = p.content ?? existing.content,
            tags = p.tags ?? existing.tags,
            published = p.published ?? existing.published,
            updatedAt = DateTimeOffset.UtcNow
        };
        await _container.UpsertItemAsync(updated, new PartitionKey(id));
        return updated;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        try { await _container.DeleteItemAsync<Post>(id, new PartitionKey(id)); return true; }
        catch { return false; }
    }
}

public class InMemoryPostStore : IPostStore
{
    private readonly ConcurrentDictionary<string, Post> _db = new();
    public Task<Post?> GetBySlugAsync(string slug) => Task.FromResult(_db.Values.FirstOrDefault(p => p.slug == slug));
    public Task<Post?> GetByIdAsync(string id) => Task.FromResult(_db.TryGetValue(id, out var p) ? p : null);
    public Task<IEnumerable<Post>> ListAsync(int skip, int take, bool includeDrafts)
    {
        var q = _db.Values.OrderByDescending(p => p.createdAt); if (!includeDrafts) q = q.Where(p => p.published).OrderByDescending(p=>p.createdAt);
        return Task.FromResult(q.Skip(skip).Take(take).AsEnumerable());
    }
    public Task<Post> CreateAsync(NewPost p)
    {
        var post = new Post(Guid.NewGuid().ToString("N"), p.slug, p.title, p.excerpt, p.content, p.tags ?? Array.Empty<string>(), DateTimeOffset.UtcNow, null, p.published);
        _db[post.id] = post; return Task.FromResult(post);
    }
    public Task<Post?> UpdateAsync(string id, UpdatePost p)
    {
        if(!_db.TryGetValue(id, out var existing)) return Task.FromResult<Post?>(null);
        var updated = existing with {
            title = p.title ?? existing.title,
            excerpt = p.excerpt ?? existing.excerpt,
            content = p.content ?? existing.content,
            tags = p.tags ?? existing.tags,
            published = p.published ?? existing.published,
            updatedAt = DateTimeOffset.UtcNow
        };
        _db[id] = updated; return Task.FromResult<Post?>(updated);
    }
    public Task<bool> DeleteAsync(string id) => Task.FromResult(_db.TryRemove(id, out _));
}
