using System.Text.Json.Nodes;
using MeterInfoAPI.Models;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MeterInfoAPI.Swagger;

internal sealed class MeterSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type != typeof(MeterInfo) || schema is not OpenApiSchema meter)
            return;

        OpenApiSchema Field(string name) => (OpenApiSchema)meter.Properties![name];

        meter.Required = new HashSet<string> { "serialNumber", "meterName", "meterType" };
        foreach (var name in meter.Required)
            Field(name).Type = JsonSchemaType.String;

        Field("serialNumber").Pattern = "^MTR-[0-9]{6}$";
        Field("meterName").MinLength = 3;
        Field("meterType").Enum = [JsonValue.Create("Domestic"), JsonValue.Create("Commercial")];
        Field("reading").Minimum = "0";
        Field("reading").Maximum = "100000";
        Field("email").Format = "email";
    }
}
