using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.Storage.Blobs;

namespace TimeTriggerFuncApp;

public class BlobTriggerFunction
{
    private readonly ILogger _logger;

    public BlobTriggerFunction(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<BlobTriggerFunction>();
    }

    [Function("BlobTriggerFunction")]
    public async Task Run(
        [BlobTrigger("samples-workitems/{name}", Connection = "AzureWebJobsStorage")] 
        BlobClient blobClient,
        string name)
    {
        var properties = await blobClient.GetPropertiesAsync();
        var blobSize = properties.Value.ContentLength;
        
        _logger.LogInformation($"Blob trigger function processed blob");
        _logger.LogInformation($"Blob Name: {name}");
        _logger.LogInformation($"Blob Size: {blobSize} bytes ({blobSize / 1024.0:F2} KB)");
    }
}

