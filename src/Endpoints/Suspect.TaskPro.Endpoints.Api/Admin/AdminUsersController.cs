namespace Suspect.TaskPro.Endpoints.Api.Admin;

using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsers;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

[Route("api/admin/users")]
[ApiController]
public class AdminUsersController : OysterFxController
{
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] SearchAdminUsersQuery query)
        => await ExecuteQueryAsync<SearchAdminUsersQuery, List<SearchAdminUsersQueryResult?>>(query);

    [HttpGet("performance")]
    public async Task<IActionResult> SearchByPerformance([FromQuery] SearchAdminUsersByPerformanceQuery query)
        => await ExecuteQueryAsync<SearchAdminUsersByPerformanceQuery, List<SearchAdminUsersByPerformanceQueryResult?>>(query);
}
