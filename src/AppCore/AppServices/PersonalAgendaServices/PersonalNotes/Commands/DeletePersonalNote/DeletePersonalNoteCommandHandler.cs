namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Commands.DeletePersonalNote;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.DeletePersonalNote;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class DeletePersonalNoteCommandHandler : CommandHandler<DeletePersonalNoteCommand, bool>
{
    private readonly IPersonalNoteCommandRepository _personalNoteCommandRepository;

    public DeletePersonalNoteCommandHandler(IPersonalNoteCommandRepository personalNoteCommandRepository)
    {
        _personalNoteCommandRepository = personalNoteCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(DeletePersonalNoteCommand command)
    {
        await _personalNoteCommandRepository.DeleteGraphByBusinessKeyAsync(command.BusinessKey);
        await _personalNoteCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}

