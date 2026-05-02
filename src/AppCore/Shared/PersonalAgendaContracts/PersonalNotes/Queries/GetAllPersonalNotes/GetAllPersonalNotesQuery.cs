namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;

using OysterFx.AppCore.Shared.Queries;

public class GetAllPersonalNotesQuery : IQuery<List<GetAllPersonalNotesQueryResult?>>
{
    public bool IncludeArchived { get; set; }
}

