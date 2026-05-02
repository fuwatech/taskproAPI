using OysterFx.AppCore.Domain.Aggregates;
using OysterFx.AppCore.Domain.ValueObjects;

namespace Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public class DailyPlan : AggregateRoot
{
    public string? Title { get; private set; }
    public DateTime PlanDate { get; private set; }

    private readonly List<DailyPlanItem> _planItems = new();
    public IReadOnlyCollection<DailyPlanItem> PlanItems => _planItems.AsReadOnly();

    protected DailyPlan() { }

    protected DailyPlan(string? title, DateTime planDate)
    {
        Title = NormalizeTitle(title);
        PlanDate = planDate.Date;
    }

    public static DailyPlan CreateInstance(string? title, DateTime planDate) => new(title, planDate);

    public void Rename(string? title)
    {
        Title = NormalizeTitle(title);
    }

    public DailyPlanItem AddPlanItem(string title)
    {
        var normalizedTitle = NormalizeRequiredTitle(title);
        if (_planItems.Any(x => string.Equals(x.Title, normalizedTitle, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("This item already exists for the selected day.");

        var nextOrder = _planItems.Count == 0 ? 1 : _planItems.Max(x => x.Order) + 1;
        var item = DailyPlanItem.CreateInstance(BusinessKey, normalizedTitle, nextOrder);
        _planItems.Add(item);
        return item;
    }

    public void RemovePlanItem(BusinessKey itemBusinessKey)
    {
        var item = _planItems.FirstOrDefault(x => x.BusinessKey == itemBusinessKey);
        if (item is not null)
            _planItems.Remove(item);
    }

    public void TogglePlanItem(BusinessKey itemBusinessKey)
    {
        var item = _planItems.FirstOrDefault(x => x.BusinessKey == itemBusinessKey)
            ?? throw new InvalidOperationException("The selected item was not found.");

        item.Toggle();
    }

    public void RenamePlanItem(BusinessKey itemBusinessKey, string title)
    {
        var item = _planItems.FirstOrDefault(x => x.BusinessKey == itemBusinessKey)
            ?? throw new InvalidOperationException("The selected item was not found.");

        item.Rename(title);
    }

    private static string? NormalizeTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return null;

        return title.Trim();
    }

    private static string NormalizeRequiredTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Item title is required.");

        return title.Trim();
    }
}
