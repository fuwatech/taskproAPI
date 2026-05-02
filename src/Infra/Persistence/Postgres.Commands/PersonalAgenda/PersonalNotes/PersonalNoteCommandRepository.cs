namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.PersonalAgenda.PersonalNotes;

using OysterFx.AppCore.Domain.ValueObjects;
using OysterFx.Infra.Persistence.RDB.Commands;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.Tasks.PersonalNotes.Commands;

public class PersonalNoteCommandRepository : CommandRepository<PersonalNote, AppCommandDbContext>, IPersonalNoteCommandRepository
{
    public PersonalNoteCommandRepository(AppCommandDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<bool> DeleteGraphByBusinessKeyAsync(BusinessKey businessKey)
    {
        var entity = GetGraph(businessKey);
        if (entity is not null && !entity.Id.Equals(default))
            _dbContext.Set<PersonalNote>().Remove(entity);

        return await Task.FromResult(true);
    }
}

