namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.PersonalNotes;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Queries;

public class PersonalNoteQueryRepository : QueryRepository<AppQueryDbContext>, IPersonalNoteQueryRepository
{
    public PersonalNoteQueryRepository(AppQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<GetPersonalNoteByBusinessKeyQueryResult?> QueryAsync(GetPersonalNoteByBusinessKeyQuery query)
    {
        var queryResult = await _dbContext.PersonalNotes
            .AsNoTracking()
            .Where(x => x.BusinessKey == query.BusinessKey)
            .Select(x => new GetPersonalNoteByBusinessKeyQueryResult
            {
                Id = x.Id,
                BusinessKey = x.BusinessKey,
                Title = x.Title,
                Content = x.Content,
                IsPinned = x.IsPinned,
                IsArchived = x.IsArchived,
                Category = x.Category,
                Color = x.Color,
            })
            .FirstOrDefaultAsync();

        return await Task.FromResult(queryResult);
    }

    public async Task<List<GetAllPersonalNotesQueryResult?>> QueryAsync(GetAllPersonalNotesQuery query)
    {
        var notesQuery = _dbContext.PersonalNotes.AsNoTracking();
        if (!query.IncludeArchived)
            notesQuery = notesQuery.Where(x => !x.IsArchived);

        var queryResult = await notesQuery
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.Id)
            .Select(x => new GetAllPersonalNotesQueryResult
            {
                Id = x.Id,
                BusinessKey = x.BusinessKey,
                Title = x.Title,
                Content = x.Content,
                IsPinned = x.IsPinned,
                IsArchived = x.IsArchived,
                Category = x.Category,
                Color = x.Color,
            })
            .ToListAsync();

        return await Task.FromResult(queryResult.Cast<GetAllPersonalNotesQueryResult?>().ToList());
    }
}

