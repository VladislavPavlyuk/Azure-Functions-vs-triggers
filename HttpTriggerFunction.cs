using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace TimeTriggerFuncApp;

public class HttpTriggerFunction
{
    private readonly ILogger _logger;

    public HttpTriggerFunction(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<HttpTriggerFunction>();
    }

    [Function("HttpTriggerFunction")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", "get")] HttpRequestData req)
    {
        _logger.LogInformation("HTTP trigger function processed a request.");

        try
        {
            string inputString = string.Empty;

            // Try to get string from query parameter first
            var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(req.Url.Query);
            if (query.TryGetValue("input", out var inputValues) && inputValues.Count > 0)
            {
                inputString = inputValues[0];
            }
            // Otherwise try to read from request body
            else if (req.Body != null)
            {
                using var reader = new StreamReader(req.Body);
                var body = await reader.ReadToEndAsync();
                if (!string.IsNullOrEmpty(body))
                {
                    // Try to parse as JSON if it's wrapped
                    try
                    {
                        var jsonDoc = JsonDocument.Parse(body);
                        if (jsonDoc.RootElement.TryGetProperty("input", out var inputElement))
                        {
                            inputString = inputElement.GetString() ?? string.Empty;
                        }
                        else
                        {
                            inputString = body.Trim('"'); // Remove quotes if it's a JSON string
                        }
                    }
                    catch
                    {
                        inputString = body;
                    }
                }
            }

            // Validate input
            if (string.IsNullOrWhiteSpace(inputString))
            {
                var errorResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await errorResponse.WriteStringAsync("Failure: Input string is required");
                return errorResponse;
            }

            // Process and return success
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("Success");
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing request");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteStringAsync($"Failure: {ex.Message}");
            return errorResponse;
        }
    }
}

