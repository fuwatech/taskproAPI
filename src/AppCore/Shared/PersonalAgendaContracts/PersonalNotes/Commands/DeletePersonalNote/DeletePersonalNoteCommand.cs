namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.DeletePersonalNote;

using OysterFx.AppCore.Shared.Commands;

public class DeletePersonalNoteCommand : ICommand<bool>
{
    public Guid BusinessKey { get; set; }
}

