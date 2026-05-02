namespace Suspect.TaskPro.Endpoints.Api.Home;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;

[Authorize]
[ApiController]
[Route("api/home")]
public class HomeController : OysterFxController
{
    [HttpGet]
    public async Task<IActionResult> Get()
        => await ExecuteQueryAsync<GetHomeQuery, GetHomeQueryResult?>(
            GetHomeQuery.CreateInstance());
}
