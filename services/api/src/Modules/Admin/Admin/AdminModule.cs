using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Admin.Application;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Admin.Infrastructure;

namespace SikkhaMontri.Modules.Admin;

public static class AdminModule
{
    public static IServiceCollection AddAdminModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AdminDbContext>(o =>
            o.UseModuleSqlServer(connectionString, AdminDbContext.SchemaName, typeof(AdminDbContext).Assembly.GetName().Name!));
        services.AddMemoryCache();
        services.AddSingleton<ISettings, SettingsReader>();
        return services;
    }
}
