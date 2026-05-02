using OysterFx.AppCore.Domain.Aggregates;

namespace Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public class PersonalNote : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public bool IsPinned { get; private set; }
    public bool IsArchived { get; private set; }
    public string? Category { get; private set; }
    public string? Color { get; private set; }

    protected PersonalNote() { }

    private PersonalNote(
        string title,
        string content,
        string? category,
        string? color)
    {
        Title = NormalizeRequired(title, "Note title is required.");
        Content = NormalizeContent(content);
        Category = NormalizeOptional(category);
        Color = NormalizeOptional(color);
    }

    public static PersonalNote CreateInstance(
        string title,
        string content,
        string? category = null,
        string? color = null)
        => new(title, content, category, color);

    public void Edit(
        string title,
        string content,
        string? category = null,
        string? color = null)
    {
        Title = NormalizeRequired(title, "Note title is required.");
        Content = NormalizeContent(content);
        Category = NormalizeOptional(category);
        Color = NormalizeOptional(color);
    }

    public void TogglePin()
    {
        IsPinned = !IsPinned;
    }

    public void Archive()
    {
        IsArchived = true;
    }

    public void Unarchive()
    {
        IsArchived = false;
    }

    private static string NormalizeRequired(string value, string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(errorMessage);

        return value.Trim();
    }

    private static string NormalizeContent(string? content)
        => string.IsNullOrWhiteSpace(content) ? string.Empty : content.Trim();

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
