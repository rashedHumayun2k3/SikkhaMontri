using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Catalogue.Application;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Catalogue.Infrastructure;

namespace SikkhaMontri.Modules.Catalogue;

public static class CatalogueModule
{
    public static IServiceCollection AddCatalogueModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CatalogueDbContext>(o =>
            o.UseModuleSqlServer(connectionString, CatalogueDbContext.SchemaName, typeof(CatalogueDbContext).Assembly.GetName().Name!));
        services.AddMemoryCache();
        services.AddScoped<GetLevels>();
        services.AddScoped<GetSubjects>();
        services.AddScoped<GetSubjectTree>();
        services.AddScoped<GetStandards>();
        services.AddScoped<GetInstitutions>();
        services.AddScoped<ICatalogueApi, CatalogueApi>();
        return services;
    }
}
