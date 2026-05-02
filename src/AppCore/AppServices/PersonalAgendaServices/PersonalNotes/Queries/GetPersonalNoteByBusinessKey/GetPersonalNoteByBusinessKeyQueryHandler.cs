namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Queries;

public class GetPersonalNoteByBusinessKeyQueryHandler : QueryHandler<GetPersonalNoteByBusinessKeyQuery, GetPersonalNoteByBusinessKeyQueryResult?>
{
    private readonly IPersonalNoteQueryRepository _personalNoteQueryRepository;

    public GetPersonalNoteByBusinessKeyQueryHandler(IPersonalNoteQueryRepository personalNoteQueryRepository)
    {
        _personalNoteQueryRepository = personalNoteQueryRepository;
    }

    public override async Task<QueryResult<GetPersonalNoteByBusinessKeyQueryResult?>> ExecuteAsync(GetPersonalNoteByBusinessKeyQuery request)
    {
        var queryResult = await _personalNoteQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}

