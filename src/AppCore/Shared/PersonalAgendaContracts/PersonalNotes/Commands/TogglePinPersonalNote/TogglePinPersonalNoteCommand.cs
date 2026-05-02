namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.TogglePinPersonalNote;

using OysterFx.AppCore.Shared.Commands;

public class TogglePinPersonalNoteCommand : ICommand<bool>
{
    public Guid BusinessKey { get; set; }
}

