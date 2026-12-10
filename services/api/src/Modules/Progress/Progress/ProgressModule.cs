using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Progress.Application;
using SikkhaMontri.Modules.Progress.Contracts;
using SikkhaMontri.Modules.Progress.Infrastructure;

namespace SikkhaMontri.Modules.Progress;

public static class ProgressModule
{
    public static IServiceCollection AddProgressModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProgressDbContext>(o =>
            o.UseModuleSqlServer(connectionString, ProgressDbContext.SchemaName, typeof(ProgressDbContext).Assembly.GetName().Name!));
        services.AddScoped<IProgressRecorder, ProgressRecorder>();
        services.AddScoped<GetHome>();
        services.AddScoped<GetProgress>();
        return services;
    }
}
