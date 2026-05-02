namespace Suspect.TaskPro.Endpoints.Api.PersonalAgenda.DailyPlans;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.AddDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.EditDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.RemoveDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.ToggleDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;
using Swashbuckle.AspNetCore.Annotations;

[Authorize]
[Route("api/PersonalAgenda/[controller]")]
public class DailyPlanController : OysterFxController
{
    [HttpGet]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime planDate)
        => await ExecuteQueryAsync<GetDailyPlanByDateQuery, GetDailyPlanByDateQueryResult?>(
            GetDailyPlanByDateQuery.CreateInstance(planDate));

    /// <summary>
    /// Adds an item to the current user's daily note for a specific day.
    /// </summary>
    /// <remarks>
    /// If the daily note for the selected day does not exist, it will be created automatically.
    ///
    /// Sample request:
    ///
    ///     POST /api/PersonalAgenda/DailyPlan/items
    ///     {
    ///       "planDate": "2026-03-15T00:00:00Z",
    ///       "planTitle": "Today's plan",
    ///       "itemTitle": "20 minutes walking"
    ///     }
    ///
    /// </remarks>
    [HttpPost("items")]
    [SwaggerOperation(Summary = "Add daily note item", Description = "Adds an item to a daily note and creates the daily note automatically if it does not exist.")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddItem([FromBody] AddDailyPlanItemCommand command)
        => await SendCommand<AddDailyPlanItemCommand, Guid>(command);

    /// <summary>
    /// Edits the title of a selected daily note item.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     PUT /api/PersonalAgenda/DailyPlan/items
    ///     {
    ///       "dailyPlanBusinessKey": "0f4c2e0b-9ac3-4dcb-bd22-4fe7fe0f3b10",
    ///       "dailyPlanItemBusinessKey": "b11be0db-4f45-4dd2-a95b-5c1a6ef35d0b",
    ///       "itemTitle": "30 minutes walking"
    ///     }
    ///
    /// </remarks>
    [HttpPut("items")]
    [SwaggerOperation(Summary = "Edit daily note item", Description = "Updates the title of a specific daily note item.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> EditItem([FromBody] EditDailyPlanItemCommand command)
        => await SendCommand<EditDailyPlanItemCommand, bool>(command);

    [HttpPost("{dailyPlanBusinessKey}/items/{dailyPlanItemBusinessKey}/toggle")]
    [SwaggerOperation(Summary = "Toggle daily note item", Description = "Marks a daily note item as done or undone.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> ToggleItem(Guid dailyPlanBusinessKey, Guid dailyPlanItemBusinessKey)
        => await SendCommand<ToggleDailyPlanItemCommand, bool>(new ToggleDailyPlanItemCommand
        {
            DailyPlanBusinessKey = dailyPlanBusinessKey,
            DailyPlanItemBusinessKey = dailyPlanItemBusinessKey,
        });

    /// <summary>
    /// Deletes an item from the selected daily note.
    /// </summary>
    [HttpDelete("{dailyPlanBusinessKey}/items/{dailyPlanItemBusinessKey}")]
    [SwaggerOperation(Summary = "Delete daily note item", Description = "Deletes a specific item from the selected daily note.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoveItem(Guid dailyPlanBusinessKey, Guid dailyPlanItemBusinessKey)
        => await SendCommand<RemoveDailyPlanItemCommand, bool>(new RemoveDailyPlanItemCommand
        {
            DailyPlanBusinessKey = dailyPlanBusinessKey,
            DailyPlanItemBusinessKey = dailyPlanItemBusinessKey,
        });
}

