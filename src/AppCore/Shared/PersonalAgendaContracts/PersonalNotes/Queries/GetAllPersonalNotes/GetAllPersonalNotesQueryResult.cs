namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;

public class GetAllPersonalNotesQueryResult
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

