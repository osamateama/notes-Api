using NotesApi.Models;

namespace NotesApi.Repositories;

public interface INoteRepository
{
    Task<IEnumerable<Note>> GetNotesByUserIdAsync(int userId, CancellationToken ct);
    Task<Note?> GetNoteByIdAsync(int id, int userId, CancellationToken ct);
    Task AddNoteAsync(Note note, CancellationToken ct);
    Task UpdateNoteAsync(Note note);
    Task DeleteNoteAsync(Note note);
    Task<bool> SaveChangesAsync(CancellationToken ct);
}