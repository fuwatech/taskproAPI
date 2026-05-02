namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Queries.GetAllPersonalNotes;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Queries;

public class GetAllPersonalNotesQueryHandler : QueryHandler<GetAllPersonalNotesQuery, List<GetAllPersonalNotesQueryResult?>>
{
    private readonly IPersonalNoteQueryRepository _personalNoteQueryRepository;

    public GetAllPersonalNotesQueryHandler(IPersonalNoteQueryRepository personalNoteQueryRepository)
    {
        _personalNoteQueryRepository = personalNoteQueryRepository;
    }

    public override async Task<QueryResult<List<GetAllPersonalNotesQueryResult?>>> ExecuteAsync(GetAllPersonalNotesQuery request)
    {
        var queryResult = await _personalNoteQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}

