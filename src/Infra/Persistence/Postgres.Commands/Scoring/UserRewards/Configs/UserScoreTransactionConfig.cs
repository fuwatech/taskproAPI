namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.UserRewards.Configs;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public class UserScoreTransactionConfig : IEntityTypeConfiguration<UserScoreTransaction>
{
    public void Configure(EntityTypeBuilder<UserScoreTransaction> builder)
    {
        builder.ToTable("UserScoreTransactions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BusinessKey).HasColumnType("uuid");
        builder.Property(x => x.UserId).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ReferenceKey).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.TransactionType).IsRequired();
        builder.Property(x => x.OccurredAt).IsRequired();
        builder.HasIndex(x => new { x.UserId, x.TransactionType, x.ReferenceKey }).IsUnique();
    }
}
