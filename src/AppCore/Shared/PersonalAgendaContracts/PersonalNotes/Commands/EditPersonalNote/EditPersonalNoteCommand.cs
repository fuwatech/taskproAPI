namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.EditPersonalNote;

using OysterFx.AppCore.Shared.Commands;

public class EditPersonalNoteCommand : ICommand<Guid>
{
    /// <summary>
    /// Personal note business key.
    /// </summary>
    /// <example>8d6d6db7-1d0e-49f0-b489-7c9b433e7f16</example>
    public Guid BusinessKey { get; set; }

    /// <summary>
    /// Updated note title.
    /// </summary>
    /// <example>Updated shopping list</example>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Updated note content.
    /// </summary>
    /// <example>Milk, bread, eggs, coffee</example>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Updated category.
    /// </summary>
    /// <example>Personal</example>
    public string? Category { get; set; }

    /// <summary>
    /// Updated display color.
    /// </summary>
    /// <example>#34A853</example>
    public string? Color { get; set; }
}

