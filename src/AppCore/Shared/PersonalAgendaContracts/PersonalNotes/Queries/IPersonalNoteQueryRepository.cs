namespace Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;

public interface IPersonalNoteQueryRepository : IQueryRepository
{
    Task<GetPersonalNoteByBusinessKeyQueryResult?> QueryAsync(GetPersonalNoteByBusinessKeyQuery query);
    Task<List<GetAllPersonalNotesQueryResult?>> QueryAsync(GetAllPersonalNotesQuery query);
}

