namespace Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

using OysterFx.AppCore.Domain.ValueObjects;
using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public interface IPersonalNoteCommandRepository : ICommandRepository<PersonalNote, long>
{
    Task<bool> DeleteGraphByBusinessKeyAsync(BusinessKey businessKey);
}
