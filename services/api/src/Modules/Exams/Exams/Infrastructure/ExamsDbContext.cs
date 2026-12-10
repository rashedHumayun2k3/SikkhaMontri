using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Exams.Domain;

namespace SikkhaMontri.Modules.Exams.Infrastructure;

public sealed class ExamsDbContext(DbContextOptions<ExamsDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "exams";
    protected override string Schema => SchemaName;

    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamScope> Scopes => Set<ExamScope>();
    public DbSet<ExamStandard> Standards => Set<ExamStandard>();
    public DbSet<ExamQuestion> Questions => Set<ExamQuestion>();
    public DbSet<ExamAttempt> Attempts => Set<ExamAttempt>();
    public DbSet<AttemptAnswer> Answers => Set<AttemptAnswer>();
    public DbSet<UserQuestionStat> QuestionStats => Set<UserQuestionStat>();
    public DbSet<UserTopicProgress> TopicProgress => Set<UserTopicProgress>();
    public DbSet<UserSubjectStat> SubjectStats => Set<UserSubjectStat>();
}

internal sealed class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> b)
    {
        b.ToTable("exams", t =>
        {
            t.HasCheckConstraint("ck_exams_kind", "kind IN ('mock','source_paper','quick_practice','live','weekly','ai_generated')");
            t.HasCheckConstraint("ck_exams_question_type", "question_type IN ('mcq','cq','written')");
            t.HasCheckConstraint("ck_exams_syllabus", "syllabus IN ('full','short')");
        });
        b.Property(x => x.Kind).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Title).HasMaxLength(200);
        b.Property(x => x.CreatedBy).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.QuestionType).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.Syllabus).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.TotalMarks).HasPrecision(7, 2);
        b.Property(x => x.NegativeMarkValue).HasPrecision(4, 2);
        b.Property(x => x.IdempotencyKey).HasMaxLength(64).IsUnicode(false);
        b.Property(x => x.RequestHash).HasMaxLength(64).IsUnicode(false);
        b.HasMany(x => x.Scopes).WithOne().HasForeignKey(s => s.ExamId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Standards).WithOne().HasForeignKey(s => s.ExamId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Questions).WithOne().HasForeignKey(s => s.ExamId).OnDelete(DeleteBehavior.Cascade);
        // Daily mock limit: the student's exams of a kind by creation time.
        b.HasIndex(x => new { x.CreatedBy, x.Kind, x.CreatedAt });
        b.HasIndex(x => new { x.CreatedBy, x.IdempotencyKey }).IsUnique().HasFilter("[idempotency_key] IS NOT NULL");
        // One shared exam per past paper.
        b.HasIndex(x => x.SourcePaperId).IsUnique().HasFilter("[kind] = 'source_paper'");
    }
}

internal sealed class ExamQuestionConfiguration : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> b)
    {
        b.ToTable("exam_questions");
        b.Property(x => x.QuestionPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.QuestionType).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Marks).HasPrecision(5, 2);
        b.HasIndex(x => new { x.ExamId, x.Position }).IsUnique();
        b.HasIndex(x => x.QuestionId);
    }
}

internal sealed class ExamScopeConfiguration : IEntityTypeConfiguration<ExamScope>
{
    public void Configure(EntityTypeBuilder<ExamScope> b) => b.ToTable("exam_scopes");
}

internal sealed class ExamStandardConfiguration : IEntityTypeConfiguration<ExamStandard>
{
    public void Configure(EntityTypeBuilder<ExamStandard> b)
    {
        b.ToTable("exam_standards");
        b.HasIndex(x => new { x.ExamId, x.StandardId }).IsUnique();
    }
}

internal sealed class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
{
    public void Configure(EntityTypeBuilder<ExamAttempt> b)
    {
        b.ToTable("exam_attempts", t => t.HasCheckConstraint("ck_exam_attempts_status", "status IN ('in_progress','submitted')"));
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.Status).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.Score).HasPrecision(7, 2);
        b.Property(x => x.SubmitKey).HasMaxLength(64).IsUnicode(false);
        b.HasOne(x => x.Exam).WithMany().HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(x => x.Answers).WithOne().HasForeignKey(a => a.AttemptId).OnDelete(DeleteBehavior.Cascade);
        // History and Home: a student's submitted attempts, newest first.
        b.HasIndex(x => new { x.UserPublicId, x.SubmittedAt });
        // At most one open sitting per student and exam (start again = resume).
        b.HasIndex(x => new { x.UserPublicId, x.ExamId }).IsUnique().HasFilter("[status] = 'in_progress'");
        // Rank among first submitted attempts.
        b.HasIndex(x => new { x.ExamId, x.IsRanked, x.Score });
        // Auto-submit sweep.
        b.HasIndex(x => new { x.Status, x.DeadlineAt });
    }
}

internal sealed class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> b)
    {
        b.ToTable("attempt_answers", t => t.HasCheckConstraint("ck_attempt_answers_option", "selected_option IN ('ka','kha','ga','gha')"));
        b.Property(x => x.SelectedOption).HasMaxLength(4).IsUnicode(false);
        b.Property(x => x.MarksAwarded).HasPrecision(5, 2);
        b.HasIndex(x => new { x.AttemptId, x.QuestionId }).IsUnique();
    }
}

internal sealed class UserQuestionStatConfiguration : IEntityTypeConfiguration<UserQuestionStat>
{
    public void Configure(EntityTypeBuilder<UserQuestionStat> b)
    {
        b.ToTable("user_question_stats");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.HasIndex(x => new { x.UserPublicId, x.QuestionId }).IsUnique();
        b.HasIndex(x => new { x.UserPublicId, x.IsMistake });
    }
}

internal sealed class UserTopicProgressConfiguration : IEntityTypeConfiguration<UserTopicProgress>
{
    public void Configure(EntityTypeBuilder<UserTopicProgress> b)
    {
        b.ToTable("user_topic_progress");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.HasIndex(x => new { x.UserPublicId, x.TopicId }).IsUnique();
    }
}

internal sealed class UserSubjectStatConfiguration : IEntityTypeConfiguration<UserSubjectStat>
{
    public void Configure(EntityTypeBuilder<UserSubjectStat> b)
    {
        b.ToTable("user_subject_stats");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.HasIndex(x => new { x.UserPublicId, x.SubjectId }).IsUnique();
    }
}
