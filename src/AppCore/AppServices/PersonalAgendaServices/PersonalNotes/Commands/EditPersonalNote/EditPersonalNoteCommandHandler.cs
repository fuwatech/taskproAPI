namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Commands.EditPersonalNote;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.EditPersonalNote;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class EditPersonalNoteCommandHandler : CommandHandler<EditPersonalNoteCommand, Guid>
{
    private readonly IPersonalNoteCommandRepository _personalNoteCommandRepository;

    public EditPersonalNoteCommandHandler(IPersonalNoteCommandRepository personalNoteCommandRepository)
    {
        _personalNoteCommandRepository = personalNoteCommandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(EditPersonalNoteCommand command)
    {
        var note = await _personalNoteCommandRepository.GetGraphAsync(command.BusinessKey);
        note.Edit(command.Title, command.Content, command.Category, command.Color);
        await _personalNoteCommandRepository.CommitAsync();
        return await OkAsync(note.BusinessKey.Value);
    }
}

