using System.Text.Json.Nodes;
using MeterInfoAPI.Controllers;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MeterInfoAPI.Swagger;

internal sealed class MeterExamplesFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.DeclaringType != typeof(MeterInfoController))
            return;

        var meter = new JsonObject
        {
            ["serialNumber"] = "MTR-123456",
            ["meterName"] = "Home Meter",
            ["reading"] = 1250.50,
            ["meterType"] = "Domestic",
            ["installationDate"] = "2025-01-15T00:00:00",
            ["email"] = "sahil@example.com"
        };

        if (operation.RequestBody?.Content is { } request)
            foreach (var media in request.Values.OfType<OpenApiMediaType>())
                media.Example = meter.DeepClone();

        meter["id"] = 1;
        var path = context.ApiDescription.RelativePath!.Contains("{id") ? "/api/meters/1" : "/api/meters";
        foreach (var (code, response) in operation.Responses!)
        {
            if (response.Content is null)
                continue;

            JsonNode? example = code switch
            {
                "200" when context.MethodInfo.Name == nameof(MeterInfoController.GetAll) => new JsonArray(meter),
                "200" or "201" => meter,
                "400" => new JsonObject
                {
                    ["title"] = "One or more validation errors occurred.",
                    ["status"] = 400, ["instance"] = path,
                    ["errors"] = new JsonObject
                    {
                        ["Reading"] = new JsonArray("Commercial meter readings must be greater than 100.")
                    }
                },
                "404" => new JsonObject
                {
                    ["title"] = "Meter Not Found", ["status"] = 404,
                    ["detail"] = "Meter with ID 1 does not exist.", ["instance"] = path
                },
                "500" => new JsonObject
                {
                    ["title"] = "Internal Server Error", ["status"] = 500,
                    ["detail"] = "The server could not complete the request. Please try again later.",
                    ["instance"] = path
                },
                _ => null
            };

            if (response.Content.TryGetValue("application/json", out var json) && json is OpenApiMediaType media)
            {
                media.Example = example;
                response.Content.Clear();
                response.Content[code.StartsWith('2') ? "application/json" : "application/problem+json"] = media;
            }
        }
    }
}
