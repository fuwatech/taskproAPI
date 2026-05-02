namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;

public class GetPersonalNoteByBusinessKeyQueryResult
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    public bool IsArchived { get; set; }
    public string? Category { get; set; }
    public string? Color { get; set; }
}

