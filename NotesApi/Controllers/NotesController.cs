using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotesController(INoteRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetMyNotes(CancellationToken ct)
    {
        var userId = GetUserId();
        var notes = await repo.GetNotesByUserIdAsync(userId, ct);
        return Ok(notes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Note>> GetNote(int id, CancellationToken ct)
    {
        var userId = GetUserId();
        var note = await repo.GetNoteByIdAsync(id, userId, ct);
        
        if (note == null) return NotFound("Note not found.");
        
        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<Note>> CreateNote(NoteDto dto, CancellationToken ct)
    {
        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            UserId = GetUserId()
        };

        await repo.AddNoteAsync(note, ct);
        await repo.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, note);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(int id, NoteDto dto, CancellationToken ct)
    {
        var userId = GetUserId();
        var note = await repo.GetNoteByIdAsync(id, userId, ct);

        if (note == null) return NotFound("Note not found or you don't have permission.");

        note.Title = dto.Title;
        note.Content = dto.Content;

        await repo.UpdateNoteAsync(note);
        await repo.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id, CancellationToken ct)
    {
        var userId = GetUserId();
        var note = await repo.GetNoteByIdAsync(id, userId, ct);

        if (note == null) return NotFound("Note not found or you don't have permission.");

        await repo.DeleteNoteAsync(note);
        await repo.SaveChangesAsync(ct);

        return NoContent();
    }

    private int GetUserId() 
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(idClaim!);
    }
}