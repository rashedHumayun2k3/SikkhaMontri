using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Exams.Application;
using SikkhaMontri.Modules.Exams.Infrastructure;

namespace SikkhaMontri.Modules.Exams;

public static class ExamsModule
{
    public static IServiceCollection AddExamsModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ExamsDbContext>(o =>
            o.UseModuleSqlServer(connectionString, ExamsDbContext.SchemaName, typeof(ExamsDbContext).Assembly.GetName().Name!));
        services.AddScoped<MockQuota>();
        services.AddScoped<CreateMock>();
        services.AddScoped<CreatePractice>();
        services.AddScoped<CreateFromPaper>();
        services.AddScoped<AttemptEngine>();
        services.AddScoped<StartAttempt>();
        services.AddScoped<GetAttempt>();
        services.AddScoped<SaveAnswers>();
        services.AddScoped<SubmitAttempt>();
        services.AddScoped<GetAttemptResult>();
        services.AddScoped<AutoSubmitExpiredAttempts>();
        services.AddScoped<GetPracticeProgress>();
        services.AddScoped<AttemptDescriber>();
        services.AddScoped<ExamTitles>();
        services.AddScoped<GetMistakes>();
        services.AddScoped<GetMyAttempts>();
        services.AddScoped<CreateRevision>();
        services.AddScoped<Contracts.IExamProgressFacts, ExamProgressFacts>();
        services.AddScoped<Application.Dev.DemoExamHistory>();
        services.AddScoped<Contracts.IExamHistory, ExamHistory>();
        return services;
    }
}
