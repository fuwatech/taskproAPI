using OysterFx.AppCore.Domain.Aggregates;
using OysterFx.AppCore.Domain.ValueObjects;

namespace Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public class DailyPlanItem : Aggregate
{
    public BusinessKey DailyPlanBusinessKey { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsDone { get; private set; }
    public int Order { get; private set; }

    protected DailyPlanItem() { }

    private DailyPlanItem(BusinessKey dailyPlanBusinessKey, string title, int order)
    {
        DailyPlanBusinessKey = dailyPlanBusinessKey;
        Title = title;
        Order = order;
    }

    public static DailyPlanItem CreateInstance(BusinessKey dailyPlanBusinessKey, string title, int order)
        => new(dailyPlanBusinessKey, title, order);

    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Item title is required.");

        Title = title.Trim();
    }

    public void Toggle()
    {
        IsDone = !IsDone;
    }

    public void SetOrder(int order)
    {
        if (order <= 0)
            throw new InvalidOperationException("Item order must be greater than zero.");

        Order = order;
    }
}
