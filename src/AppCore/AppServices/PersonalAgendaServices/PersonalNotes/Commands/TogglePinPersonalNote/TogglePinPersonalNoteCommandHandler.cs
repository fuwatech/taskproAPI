namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Commands.TogglePinPersonalNote;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.TogglePinPersonalNote;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class TogglePinPersonalNoteCommandHandler : CommandHandler<TogglePinPersonalNoteCommand, bool>
{
    private readonly IPersonalNoteCommandRepository _personalNoteCommandRepository;

    public TogglePinPersonalNoteCommandHandler(IPersonalNoteCommandRepository personalNoteCommandRepository)
    {
        _personalNoteCommandRepository = personalNoteCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(TogglePinPersonalNoteCommand command)
    {
        var note = await _personalNoteCommandRepository.GetGraphAsync(command.BusinessKey);
        note.TogglePin();
        await _personalNoteCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}

