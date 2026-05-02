namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Commands.ArchivePersonalNote;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.ArchivePersonalNote;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class ArchivePersonalNoteCommandHandler : CommandHandler<ArchivePersonalNoteCommand, bool>
{
    private readonly IPersonalNoteCommandRepository _personalNoteCommandRepository;

    public ArchivePersonalNoteCommandHandler(IPersonalNoteCommandRepository personalNoteCommandRepository)
    {
        _personalNoteCommandRepository = personalNoteCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(ArchivePersonalNoteCommand command)
    {
        var note = await _personalNoteCommandRepository.GetGraphAsync(command.BusinessKey);
        if (command.IsArchived)
            note.Archive();
        else
            note.Unarchive();

        await _personalNoteCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}

