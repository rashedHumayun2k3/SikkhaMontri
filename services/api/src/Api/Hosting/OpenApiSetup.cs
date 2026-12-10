using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace SikkhaMontri.Api.Hosting;

public static class OpenApiSetup
{
    /// <summary>OpenAPI from the code is the contract (docs/backend-api). Adds the bearer scheme for the generated client.</summary>
    public static IServiceCollection AddApiOpenApi(this IServiceCollection services) =>
        services.AddOpenApi("v1", o =>
        {
            o.AddDocumentTransformer((doc, _, _) =>
            {
                doc.Info = new OpenApiInfo { Title = "SikkhaMontri main API", Version = "v1" };
                doc.Components ??= new OpenApiComponents();
                doc.Components.SecuritySchemes["bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
                };
                doc.SecurityRequirements.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "bearer" } }] = [],
                });
                return Task.CompletedTask;
            });
            // [AsParameters] records name query parameters after their PascalCase properties; binding is case-insensitive,
            // so publish them camelCase as the API doc writes them (q, limit, includeAnswers).
            o.AddOperationTransformer((op, _, _) =>
            {
                foreach (var p in op.Parameters ?? [])
                    if (p.In == ParameterLocation.Query && p.Name.Length > 0 && char.IsUpper(p.Name[0]))
                        p.Name = char.ToLowerInvariant(p.Name[0]) + p.Name[1..];
                return Task.CompletedTask;
            });
        });
}
