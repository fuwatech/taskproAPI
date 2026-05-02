namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.PersonalAgenda.DailyPlans.Configs;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public class DailyPlanConfig : IEntityTypeConfiguration<DailyPlan>
{
    public void Configure(EntityTypeBuilder<DailyPlan> builder)
    {
        builder.ToTable("DailyPlans");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(300);

        builder.Property(x => x.PlanDate)
            .HasColumnType("date");

        builder.OwnsMany(x => x.PlanItems, item =>
        {
            item.ToTable("DailyPlanItems");

            item.WithOwner().HasForeignKey("DailyPlanId");

            item.Property<long>("Id");
            item.HasKey("Id");

            item.Property(x => x.BusinessKey)
                .HasColumnType("uuid");

            item.Property(x => x.DailyPlanBusinessKey)
                .HasColumnType("uuid");

            item.Property(x => x.Title)
                .HasMaxLength(300);

            item.Property(x => x.IsDone);
            item.Property(x => x.Order);
        });

        builder.Navigation(x => x.PlanItems).AutoInclude();
    }
}

