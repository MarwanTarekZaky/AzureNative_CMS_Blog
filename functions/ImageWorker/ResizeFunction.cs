
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

public class ResizeFunction
{
    private readonly ILogger _logger;
    public ResizeFunction(ILoggerFactory loggerFactory){ _logger = loggerFactory.CreateLogger<ResizeFunction>(); }

    [Function("ResizeOnUpload")]
    public async Task Run([BlobTrigger("media/{name}", Connection = "AzureWebJobsStorage")] Stream input, string name)
    {
        _logger.LogInformation("Blob trigger: {name}", name);
        using var image = await Image.LoadAsync(input);
        image.Mutate(x => x.Resize(new ResizeOptions{ Mode = ResizeMode.Max, Size = new Size(1280, 1280) }));
        var conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
        var client = new BlobContainerClient(conn, "media-resized");
        await client.CreateIfNotExistsAsync();
        var blob = client.GetBlockBlobClient(name);
        using var ms = new MemoryStream();
        await image.SaveAsJpegAsync(ms); ms.Position=0;
        await blob.UploadAsync(ms, overwrite: true);
    }
}
