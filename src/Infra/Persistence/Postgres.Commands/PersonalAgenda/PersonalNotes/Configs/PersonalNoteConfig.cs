namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.PersonalAgenda.PersonalNotes.Configs;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public class PersonalNoteConfig : IEntityTypeConfiguration<PersonalNote>
{
    public void Configure(EntityTypeBuilder<PersonalNote> builder)
    {
        builder.ToTable("PersonalNotes");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(300);

        builder.Property(x => x.Content)
            .HasMaxLength(4000);

        builder.Property(x => x.Category)
            .HasMaxLength(150);

        builder.Property(x => x.Color)
            .HasMaxLength(50);

        builder.Property(x => x.IsPinned);
        builder.Property(x => x.IsArchived);
    }
}

