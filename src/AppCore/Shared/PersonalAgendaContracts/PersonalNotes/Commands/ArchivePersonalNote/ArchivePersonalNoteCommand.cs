namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.ArchivePersonalNote;

using OysterFx.AppCore.Shared.Commands;

public class ArchivePersonalNoteCommand : ICommand<bool>
{
    public Guid BusinessKey { get; set; }
    public bool IsArchived { get; set; }
}

