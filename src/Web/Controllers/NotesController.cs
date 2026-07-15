using CleanArch.Application.Common.Models;
using CleanArch.Application.Notes.Commands.CreateNote;
using CleanArch.Application.Notes.Commands.DeleteNote;
using CleanArch.Application.Notes.Queries.GetNotes;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Web.Controllers;

// Same Notes feature the Blazor page uses, exposed over HTTP for external
// clients. Both call the same MediatR handlers — one source of truth.
[ApiController]
[Route("api/notes")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class NotesController : ControllerBase
{
    private readonly ISender _sender;

    public NotesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<NoteDto>>> GetAll()
        => Ok(await _sender.Send(new GetNotesQuery()));

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateNoteCommand command)
        => Ok(await _sender.Send(command));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _sender.Send(new DeleteNoteCommand(id));
        return NoContent();
    }
}
