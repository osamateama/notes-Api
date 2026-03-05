using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Repositories;

public class NoteRepository(AppDbContext context) : INoteRepository
{
    public async Task<IEnumerable<Note>> GetNotesByUserIdAsync(int userId, CancellationToken ct)
    {
        return await context.Notes
            .Where(n => n.UserId == userId)
            .AsNoTracking() 
            .ToListAsync(ct);
    }

    public async Task<Note?> GetNoteByIdAsync(int id, int userId, CancellationToken ct)=>
         await context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, ct);

    public async Task AddNoteAsync(Note note, CancellationToken ct)=>
        await context.Notes.AddAsync(note, ct);

    public async Task UpdateNoteAsync(Note note)
    {
        context.Notes.Update(note);
        await Task.CompletedTask;
    }

    public async Task DeleteNoteAsync(Note note)
    {
        context.Notes.Remove(note);
        await Task.CompletedTask;
    }

    public async Task<bool> SaveChangesAsync(CancellationToken ct)=>
         await context.SaveChangesAsync(ct) > 0;
}