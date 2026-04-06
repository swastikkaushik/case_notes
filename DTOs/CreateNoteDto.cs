using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class CreateNoteDto
{
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(10_000)]
    public string? Content { get; set; }
}
