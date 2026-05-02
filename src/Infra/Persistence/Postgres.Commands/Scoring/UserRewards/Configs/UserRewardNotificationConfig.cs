namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.UserRewards.Configs;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public class UserRewardNotificationConfig : IEntityTypeConfiguration<UserRewardNotification>
{
    public void Configure(EntityTypeBuilder<UserRewardNotification> builder)
    {
        builder.ToTable("UserRewardNotifications");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BusinessKey).HasColumnType("uuid");
        builder.Property(x => x.UserId).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.RelatedTransactionBusinessKey).HasColumnType("uuid");
        builder.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt });
    }
}
