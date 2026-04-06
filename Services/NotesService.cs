using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;
using NotesApi.Services.Interfaces;

namespace NotesApi.Services;

public class NotesService : INotesService
{
    private readonly AppDbContext _db;

    public NotesService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<NoteDto>> GetMyNotesAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _db.Notes
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.UpdatedAtUtc)
            .Select(n => ToDto(n))
            .ToListAsync(cancellationToken);
    }

    public async Task<NoteDto?> GetByIdAsync(int userId, int noteId, CancellationToken cancellationToken = default)
    {
        var note = await _db.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId, cancellationToken);

        return note is null ? null : ToDto(note);
    }

    public async Task<NoteDto> CreateAsync(int userId, CreateNoteDto dto, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var note = new Note
        {
            Title = dto.Title.Trim(),
            Content = dto.Content,
            UserId = userId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(note);
    }

    public async Task<NoteDto?> UpdateAsync(int userId, int noteId, UpdateNoteDto dto, CancellationToken cancellationToken = default)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId, cancellationToken);
        if (note is null)
            return null;

        note.Title = dto.Title.Trim();
        note.Content = dto.Content;
        note.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(note);
    }

    public async Task<bool> DeleteAsync(int userId, int noteId, CancellationToken cancellationToken = default)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId, cancellationToken);
        if (note is null)
            return false;

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<NoteDto>> GetAllNotesForAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Notes
            .AsNoTracking()
            .OrderByDescending(n => n.UpdatedAtUtc)
            .Select(n => ToDto(n))
            .ToListAsync(cancellationToken);
    }

    private static NoteDto ToDto(Note n) => new()
    {
        Id = n.Id,
        Title = n.Title,
        Content = n.Content,
        CreatedAtUtc = n.CreatedAtUtc,
        UpdatedAtUtc = n.UpdatedAtUtc
    };
}
