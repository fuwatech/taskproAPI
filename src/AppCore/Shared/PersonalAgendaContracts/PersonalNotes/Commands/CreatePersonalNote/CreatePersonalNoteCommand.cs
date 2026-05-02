namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.CreatePersonalNote;

using OysterFx.AppCore.Shared.Commands;

public class CreatePersonalNoteCommand : ICommand<Guid>
{
    /// <summary>
    /// Note title.
    /// </summary>
    /// <example>Shopping list</example>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Note content.
    /// </summary>
    /// <example>Milk, bread, eggs</example>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Optional note category.
    /// </summary>
    /// <example>Personal</example>
    public string? Category { get; set; }

    /// <summary>
    /// Optional display color.
    /// </summary>
    /// <example>#F4B400</example>
    public string? Color { get; set; }
}

