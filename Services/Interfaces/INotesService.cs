using NotesApi.DTOs;

namespace NotesApi.Services.Interfaces;

public interface INotesService
{
    Task<List<NoteDto>> GetMyNotesAsync(int userId, CancellationToken cancellationToken = default);
    Task<NoteDto?> GetByIdAsync(int userId, int noteId, CancellationToken cancellationToken = default);
    Task<NoteDto> CreateAsync(int userId, CreateNoteDto dto, CancellationToken cancellationToken = default);
    Task<NoteDto?> UpdateAsync(int userId, int noteId, UpdateNoteDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int userId, int noteId, CancellationToken cancellationToken = default);
    Task<List<NoteDto>> GetAllNotesForAdminAsync(CancellationToken cancellationToken = default);
}
