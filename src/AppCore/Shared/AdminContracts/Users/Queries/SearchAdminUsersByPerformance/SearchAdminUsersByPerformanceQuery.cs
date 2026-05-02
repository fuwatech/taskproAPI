namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

using OysterFx.AppCore.Shared.Queries;

public class SearchAdminUsersByPerformanceQuery : IQuery<List<SearchAdminUsersByPerformanceQueryResult?>>
{
    public string? UserId { get; set; }
    public string? MobileNumber { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public decimal? MinCompletionPercent { get; set; }
    public decimal? MaxCompletionPercent { get; set; }
    public decimal? MinFinalPercent { get; set; }
    public decimal? MaxFinalPercent { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
