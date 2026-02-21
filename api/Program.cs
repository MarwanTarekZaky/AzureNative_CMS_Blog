
using Cms.Api;
using Microsoft.Azure.Cosmos;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo{ Title = "CMS API", Version="v1" }));

// Choose Cosmos or InMemory
var csEndpoint = builder.Configuration["Cosmos:Endpoint"];
var csKey = builder.Configuration["Cosmos:Key"];
var csDb = builder.Configuration["Cosmos:Database"] ?? "cmsdb";
var csContainer = builder.Configuration["Cosmos:Container"] ?? "posts";

if(!string.IsNullOrWhiteSpace(csEndpoint) && !string.IsNullOrWhiteSpace(csKey))
{
    var cosmos = new CosmosClient(csEndpoint, csKey);
    var dbResp = await cosmos.CreateDatabaseIfNotExistsAsync(csDb);
    var cResp = await dbResp.Database.CreateContainerIfNotExistsAsync(csContainer, partitionKeyPath: "/id");
    builder.Services.AddSingleton<IPostStore>(new CosmosPostStore(cResp.Container));
}
else
{
    builder.Services.AddSingleton<IPostStore, InMemoryPostStore>();
}

var app = builder.Build();

app.UseSwagger(); app.UseSwaggerUI();

// Posts endpoints
app.MapGet("/api/posts", async (int page=1, int pageSize=10, bool drafts=false, IPostStore store) =>
{
    page = Math.Max(1,page); pageSize = Math.Clamp(pageSize,1,100);
    var items = await store.ListAsync((page-1)*pageSize, pageSize, drafts);
    return Results.Ok(items);
});

app.MapGet("/api/posts/slug/{slug}", async (string slug, IPostStore store) =>
{
    var p = await store.GetBySlugAsync(slug); return p is null? Results.NotFound(): Results.Ok(p);
});

app.MapGet("/api/posts/{id}", async (string id, IPostStore store) =>
{
    var p = await store.GetByIdAsync(id); return p is null? Results.NotFound(): Results.Ok(p);
});

app.MapPost("/api/posts", async (NewPost post, IPostStore store) => Results.Created("/api/posts", await store.CreateAsync(post)));

app.MapPatch("/api/posts/{id}", async (string id, UpdatePost patch, IPostStore store) =>
{
    var p = await store.UpdateAsync(id, patch); return p is null? Results.NotFound(): Results.Ok(p);
});

app.MapDelete("/api/posts/{id}", async (string id, IPostStore store) => (await store.DeleteAsync(id))? Results.NoContent(): Results.NotFound());

// Health
app.MapGet("/health", () => Results.Ok(new { ok = true }));

var url = app.Configuration["Http:Url"] ?? "http://0.0.0.0:8085";
app.Run(url);
