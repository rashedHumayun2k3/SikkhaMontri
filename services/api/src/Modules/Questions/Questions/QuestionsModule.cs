using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Questions.Application;
using SikkhaMontri.Modules.Questions.Contracts;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions;

public static class QuestionsModule
{
    public static IServiceCollection AddQuestionsModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<QuestionsDbContext>(o =>
            o.UseModuleSqlServer(connectionString, QuestionsDbContext.SchemaName, typeof(QuestionsDbContext).Assembly.GetName().Name!));
        services.AddScoped<QuestionMapper>();
        services.AddScoped<ExplanationQuota>();
        services.AddScoped<UnlockExplanation>();
        services.AddScoped<GetQuestions>();
        services.AddScoped<GetQuestion>();
        services.AddScoped<GetPapers>();
        services.AddScoped<GetPaper>();
        services.AddScoped<SearchQuestions>();
        services.AddScoped<SetBookmark>();
        services.AddScoped<GetBookmarks>();
        services.AddScoped<Application.Dev.DemoBookmarks>();
        services.AddScoped<ReportQuestion>();
        services.AddScoped<IQuestionStats, QuestionStats>();
        services.AddScoped<IExamQuestionSource, ExamQuestionSource>();
        return services;
    }
}
