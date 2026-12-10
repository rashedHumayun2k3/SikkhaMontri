using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikkhaMontri.BuildingBlocks.Persistence;
using SikkhaMontri.Modules.Questions.Domain;

namespace SikkhaMontri.Modules.Questions.Infrastructure;

public sealed class QuestionsDbContext(DbContextOptions<QuestionsDbContext> options) : ModuleDbContext(options)
{
    public const string SchemaName = "questions";
    protected override string Schema => SchemaName;

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionVersion> Versions => Set<QuestionVersion>();
    public DbSet<QuestionStimulus> Stimuli => Set<QuestionStimulus>();
    public DbSet<QuestionStandardTag> StandardTags => Set<QuestionStandardTag>();
    public DbSet<QuestionSourceLabel> SourceLabels => Set<QuestionSourceLabel>();
    public DbSet<SourcePaper> SourcePapers => Set<SourcePaper>();
    public DbSet<SourcePaperQuestion> SourcePaperQuestions => Set<SourcePaperQuestion>();
    public DbSet<Explanation> Explanations => Set<Explanation>();
    public DbSet<ExplanationUnlock> ExplanationUnlocks => Set<ExplanationUnlock>();
    public DbSet<QuestionBookmark> Bookmarks => Set<QuestionBookmark>();
    public DbSet<QuestionReport> Reports => Set<QuestionReport>();
}

internal sealed class QuestionBookmarkConfiguration : IEntityTypeConfiguration<QuestionBookmark>
{
    public void Configure(EntityTypeBuilder<QuestionBookmark> b)
    {
        b.ToTable("question_bookmarks");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.HasOne<Question>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.UserPublicId, x.QuestionId }).IsUnique();
    }
}

internal sealed class QuestionReportConfiguration : IEntityTypeConfiguration<QuestionReport>
{
    public void Configure(EntityTypeBuilder<QuestionReport> b)
    {
        b.ToTable("question_reports", t =>
        {
            t.HasCheckConstraint("ck_question_reports_reason", "reason IN ('wrong_answer','wrong_question','typo','explanation','other')");
            t.HasCheckConstraint("ck_question_reports_status", "status IN ('open','fixed','rejected')");
        });
        b.Property(x => x.PublicId).HasMaxLength(12).IsUnicode(false);
        b.HasIndex(x => x.PublicId).IsUnique();
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        b.Property(x => x.Reason).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Note).HasMaxLength(500);
        b.Property(x => x.Status).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.ResolutionNote).HasMaxLength(500);
        b.HasOne<Question>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.QuestionId, x.Status });
        b.HasIndex(x => new { x.UserPublicId, x.CreatedAt });
    }
}

internal sealed class ExplanationConfiguration : IEntityTypeConfiguration<Explanation>
{
    public void Configure(EntityTypeBuilder<Explanation> b)
    {
        b.ToTable("explanations", t =>
        {
            t.HasCheckConstraint("ck_explanations_author_type", "author_type IN ('ai','teacher')");
            t.HasCheckConstraint("ck_explanations_status", "status IN ('draft','approved')");
            t.HasCheckConstraint("ck_explanations_cq_part", "cq_part IS NULL OR cq_part IN ('ka','kha','ga','gha')");
        });
        b.Property(x => x.CqPart).HasMaxLength(4).IsUnicode(false);
        b.Property(x => x.BodyMd).HasColumnType("nvarchar(max)");
        b.Property(x => x.AuthorType).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.AiModel).HasMaxLength(60).IsUnicode(false);
        b.Property(x => x.Status).HasMaxLength(10).IsUnicode(false);
        b.HasOne<Question>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.QuestionId, x.CqPart, x.Status });
        b.HasData(QuestionsSeed.Explanations);
    }
}

internal sealed class ExplanationUnlockConfiguration : IEntityTypeConfiguration<ExplanationUnlock>
{
    public void Configure(EntityTypeBuilder<ExplanationUnlock> b)
    {
        b.ToTable("explanation_unlocks");
        b.Property(x => x.UserPublicId).HasMaxLength(12).IsUnicode(false);
        // "" = the whole question, so the unique index also covers non-CQ unlocks (NULLs would not collide).
        b.Property(x => x.CqPart).HasMaxLength(4).IsUnicode(false);
        b.HasOne<Question>().WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.UserPublicId, x.QuestionId, x.CqPart, x.UnlockedOn }).IsUnique();
        b.HasIndex(x => new { x.UserPublicId, x.UnlockedOn });
    }
}

internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> b)
    {
        b.ToTable("questions", t =>
        {
            t.HasCheckConstraint("ck_questions_type", "type IN ('mcq','mcq_statement','cq','written','knowledge','comprehension')");
            t.HasCheckConstraint("ck_questions_status",
                "status IN ('draft','in_review','changes_requested','approved','published','archived')");
            t.HasCheckConstraint("ck_questions_difficulty", "difficulty BETWEEN 1 AND 5");
            t.HasCheckConstraint("ck_questions_published_version", "status <> 'published' OR published_version IS NOT NULL");
        });
        b.Property(x => x.Type).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Status).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.Marks).HasPrecision(5, 2);
        b.Property(x => x.RowVersion).IsRowVersion();
        // Binary collation: the text is normalised in C# (QuestionSearchText), and the default Latin collation gives Bangla letters no weight.
        b.Property(x => x.SearchText).HasColumnType("nvarchar(max)").UseCollation("Latin1_General_100_BIN2");
        b.HasOne(x => x.Stimulus).WithMany().HasForeignKey(x => x.StimulusId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(x => x.Versions).WithOne().HasForeignKey(v => v.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Standards).WithOne().HasForeignKey(s => s.QuestionId).OnDelete(DeleteBehavior.Cascade);
        b.HasMany(x => x.Labels).WithOne().HasForeignKey(l => l.QuestionId).OnDelete(DeleteBehavior.Cascade);
        // Lookups from the design doc: questions(chapter_id, topic_id, status).
        b.HasIndex(x => new { x.ChapterId, x.TopicId, x.Status });
        b.HasIndex(x => new { x.SubjectId, x.Status });
        b.HasIndex(x => x.StimulusId);
        b.HasData(QuestionsSeed.Questions);
    }
}

internal sealed class QuestionVersionConfiguration : IEntityTypeConfiguration<QuestionVersion>
{
    public void Configure(EntityTypeBuilder<QuestionVersion> b)
    {
        b.ToTable("question_versions");
        b.Property(x => x.BodyJson).HasColumnType("nvarchar(max)");
        b.HasIndex(x => new { x.QuestionId, x.VersionNo }).IsUnique();
        b.HasData(QuestionsSeed.Versions);
    }
}

internal sealed class QuestionStimulusConfiguration : IEntityTypeConfiguration<QuestionStimulus>
{
    public void Configure(EntityTypeBuilder<QuestionStimulus> b)
    {
        b.ToTable("question_stimuli");
        b.Property(x => x.BodyMd).HasColumnType("nvarchar(max)");
        b.HasData(QuestionsSeed.Stimuli);
    }
}

internal sealed class QuestionStandardTagConfiguration : IEntityTypeConfiguration<QuestionStandardTag>
{
    public void Configure(EntityTypeBuilder<QuestionStandardTag> b)
    {
        b.ToTable("question_standard_tags");
        b.HasIndex(x => new { x.QuestionId, x.StandardId }).IsUnique();
        b.HasIndex(x => x.StandardId);
        b.HasData(QuestionsSeed.StandardTags);
    }
}

internal sealed class QuestionSourceLabelConfiguration : IEntityTypeConfiguration<QuestionSourceLabel>
{
    public void Configure(EntityTypeBuilder<QuestionSourceLabel> b)
    {
        b.ToTable("question_source_labels");
        b.Property(x => x.Label).HasMaxLength(100);
    }
}

internal sealed class SourcePaperConfiguration : IEntityTypeConfiguration<SourcePaper>
{
    public void Configure(EntityTypeBuilder<SourcePaper> b)
    {
        b.ToTable("source_papers", t =>
        {
            t.HasCheckConstraint("ck_source_papers_kind",
                "kind IN ('board_mcq','board_cq','test_paper','admission_mcq','admission_written','bcs','ntrca')");
            t.HasCheckConstraint("ck_source_papers_filter", "filter IS NULL OR filter IN ('board','madrasa','college')");
        });
        b.Property(x => x.Kind).HasMaxLength(20).IsUnicode(false);
        b.Property(x => x.TitleBn).HasMaxLength(200);
        b.Property(x => x.SessionLabel).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.Filter).HasMaxLength(10).IsUnicode(false);
        b.Property(x => x.TotalMarks).HasPrecision(6, 2);
        b.HasIndex(x => new { x.SubjectId, x.Kind, x.Year });
        b.HasIndex(x => new { x.InstitutionId, x.Year });
        b.HasData(QuestionsSeed.SourcePapers);
    }
}

internal sealed class SourcePaperQuestionConfiguration : IEntityTypeConfiguration<SourcePaperQuestion>
{
    public void Configure(EntityTypeBuilder<SourcePaperQuestion> b)
    {
        b.ToTable("source_paper_questions");
        b.Property(x => x.Marks).HasPrecision(5, 2);
        b.HasOne(x => x.SourcePaper).WithMany(p => p.Questions).HasForeignKey(x => x.SourcePaperId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Question).WithMany().HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.SourcePaperId, x.QuestionNo }).IsUnique();
        b.HasIndex(x => x.QuestionId);
        b.HasQueryFilter(x => x.SourcePaper!.DeletedAt == null && x.Question!.DeletedAt == null);
        b.HasData(QuestionsSeed.PaperQuestions);
    }
}
