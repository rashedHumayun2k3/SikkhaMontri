using Microsoft.EntityFrameworkCore;
using SikkhaMontri.Modules.Admin.Infrastructure;
using SikkhaMontri.Modules.Catalogue.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Questions.Infrastructure;
using SikkhaMontri.Modules.Exams.Infrastructure;
using SikkhaMontri.Modules.Progress.Infrastructure;

namespace SikkhaMontri.Api.Hosting;

public static class Database
{
    /// <summary>Applies every module's migrations (creates the database the first time). Each module has its own schema and history.</summary>
    public static async Task MigrateAllAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        DbContext[] contexts =
        [
            scope.ServiceProvider.GetRequiredService<AdminDbContext>(),
            scope.ServiceProvider.GetRequiredService<CatalogueDbContext>(),
            scope.ServiceProvider.GetRequiredService<IdentityDbContext>(),
            scope.ServiceProvider.GetRequiredService<QuestionsDbContext>(),
            scope.ServiceProvider.GetRequiredService<ExamsDbContext>(),
            scope.ServiceProvider.GetRequiredService<ProgressDbContext>(),
        ];
        foreach (var db in contexts) await db.Database.MigrateAsync(ct);
    }

    /// <summary>True while dotnet-getdocument loads the app to write the OpenAPI file at build time.</summary>
    public static bool IsBuildTimeDocumentGeneration() =>
        AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "GetDocument.Insider");
}
