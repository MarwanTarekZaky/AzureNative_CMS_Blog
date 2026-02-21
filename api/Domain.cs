
using System.ComponentModel.DataAnnotations;

namespace Cms.Api;

public record Post(
    string id,
    string slug,
    string title,
    string excerpt,
    string content,
    string[] tags,
    DateTimeOffset createdAt,
    DateTimeOffset? updatedAt,
    bool published
);

public record NewPost(string slug, string title, string excerpt, string content, string[] tags, bool published);
public record UpdatePost(string? title, string? excerpt, string? content, string[]? tags, bool? published);

public interface IPostStore
{
    Task<Post?> GetBySlugAsync(string slug);
    Task<Post?> GetByIdAsync(string id);
    Task<IEnumerable<Post>> ListAsync(int skip, int take, bool includeDrafts);
    Task<Post> CreateAsync(NewPost p);
    Task<Post?> UpdateAsync(string id, UpdatePost p);
    Task<bool> DeleteAsync(string id);
}
