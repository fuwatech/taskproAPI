namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;

using OysterFx.AppCore.Shared.Queries;

public class GetPersonalNoteByBusinessKeyQuery : IQuery<GetPersonalNoteByBusinessKeyQueryResult?>
{
    public Guid BusinessKey { get; set; }

    public static GetPersonalNoteByBusinessKeyQuery CreateInstance(Guid businessKey)
        => new() { BusinessKey = businessKey };
}

