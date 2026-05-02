namespace Suspect.TaskPro.Endpoints.Api.Scoring.DailyScores;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetAllDailyScores;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

[Authorize]
[Route("api/scoring/[controller]")]
public class DailyScoreController : OysterFxController
{
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
        => await ExecuteQueryAsync<GetLatestDailyScoreQuery, GetLatestDailyScoreQueryResult?>(
            GetLatestDailyScoreQuery.CreateInstance());

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllDailyScoresQuery query)
        => await ExecuteQueryAsync<GetAllDailyScoresQuery, List<GetAllDailyScoresQueryResult?>>(query);
}
