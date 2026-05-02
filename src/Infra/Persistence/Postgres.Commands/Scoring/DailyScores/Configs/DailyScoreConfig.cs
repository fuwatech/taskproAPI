namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.DailyScores.Configs;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public class DailyScoreConfig : IEntityTypeConfiguration<DailyScore>
{
    public void Configure(EntityTypeBuilder<DailyScore> builder)
    {
        builder.ToTable("DailyScores");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
            .HasMaxLength(50);

        builder.Property(x => x.ScoreDate)
            .HasColumnType("date");

        builder.Property(x => x.CompletionPercent)
            .HasPrecision(5, 2);

        builder.Property(x => x.FinalPercent)
            .HasPrecision(5, 2);

        builder.Property(x => x.TotalSchedules);
        builder.Property(x => x.CompletedSchedules);
        builder.Property(x => x.BaseScore);
        builder.Property(x => x.BonusScore);
        builder.Property(x => x.PenaltyScore);
        builder.Property(x => x.FinalScore);
        builder.Property(x => x.IsCalculated);
        builder.Property(x => x.CalculatedAt);
    }
}


