namespace Suspect.TaskPro.Endpoints.Api.PersonalAgenda.PersonalNotes;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OysterFx.Endpoints.Api.Controllers;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.ArchivePersonalNote;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.CreatePersonalNote;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.DeletePersonalNote;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.EditPersonalNote;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Commands.TogglePinPersonalNote;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetAllPersonalNotes;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.PersonalNotes.Queries.GetPersonalNoteByBusinessKey;
using Swashbuckle.AspNetCore.Annotations;

[Authorize]
[Route("api/PersonalAgenda/[controller]")]
public class PersonalNoteController : OysterFxController
{
    /// <summary>
    /// Creates a personal note for the current user.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/PersonalAgenda/PersonalNote
    ///     {
    ///       "title": "Shopping list",
    ///       "content": "Milk, bread, eggs",
    ///       "category": "Personal",
    ///       "color": "#F4B400"
    ///     }
    ///
    /// </remarks>
    [HttpPost]
    [SwaggerOperation(Summary = "Create personal note", Description = "Creates a new personal note for the current user.")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create([FromBody] CreatePersonalNoteCommand command)
        => await SendCommand<CreatePersonalNoteCommand, Guid>(command);

    [HttpPut]
    [SwaggerOperation(Summary = "Edit personal note", Description = "Updates an existing personal note for the current user.")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    public async Task<IActionResult> Edit([FromBody] EditPersonalNoteCommand command)
        => await SendCommand<EditPersonalNoteCommand, Guid>(command);

    /// <summary>
    /// Deletes a personal note by business key.
    /// </summary>
    [HttpDelete("{businessKey}")]
    [SwaggerOperation(Summary = "Delete personal note", Description = "Deletes a personal note for the current user.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid businessKey)
        => await SendCommand<DeletePersonalNoteCommand, bool>(new DeletePersonalNoteCommand { BusinessKey = businessKey });

    /// <summary>
    /// Toggles the pin status of a personal note.
    /// </summary>
    [HttpPost("{businessKey}/toggle-pin")]
    [SwaggerOperation(Summary = "Toggle personal note pin", Description = "Pins or unpins a personal note for the current user.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> TogglePin(Guid businessKey)
        => await SendCommand<TogglePinPersonalNoteCommand, bool>(new TogglePinPersonalNoteCommand { BusinessKey = businessKey });

    /// <summary>
    /// Sets the archive state of a personal note.
    /// </summary>
    /// <remarks>
    /// Sample request body:
    ///
    ///     true
    ///
    /// </remarks>
    [HttpPost("{businessKey}/archive")]
    [SwaggerOperation(Summary = "Archive or unarchive personal note", Description = "Sets the archive state for a personal note.")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> SetArchive(Guid businessKey, [FromBody] bool isArchived)
        => await SendCommand<ArchivePersonalNoteCommand, bool>(new ArchivePersonalNoteCommand
        {
            BusinessKey = businessKey,
            IsArchived = isArchived,
        });

    [HttpGet("{businessKey}")]
    public async Task<IActionResult> Get(Guid businessKey)
        => await ExecuteQueryAsync<GetPersonalNoteByBusinessKeyQuery, GetPersonalNoteByBusinessKeyQueryResult?>(
            GetPersonalNoteByBusinessKeyQuery.CreateInstance(businessKey));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllPersonalNotesQuery query)
        => await ExecuteQueryAsync<GetAllPersonalNotesQuery, List<GetAllPersonalNotesQueryResult?>>(query);
}

