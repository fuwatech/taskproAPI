namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Commands.CreatePersonalNote;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.CreatePersonalNote;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class CreatePersonalNoteCommandHandler : CommandHandler<CreatePersonalNoteCommand, Guid>
{
    private readonly IPersonalNoteCommandRepository _personalNoteCommandRepository;

    public CreatePersonalNoteCommandHandler(IPersonalNoteCommandRepository personalNoteCommandRepository)
    {
        _personalNoteCommandRepository = personalNoteCommandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(CreatePersonalNoteCommand command)
    {
        var note = PersonalNote.CreateInstance(command.Title, command.Content, command.Category, command.Color);
        await _personalNoteCommandRepository.InsertAsync(note);
        await _personalNoteCommandRepository.CommitAsync();
        return await OkAsync(note.BusinessKey.Value);
    }
}

