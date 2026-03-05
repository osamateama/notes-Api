using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class NoteDto
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(50, ErrorMessage = "Title cannot exceed 50 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage =  "Content is required.")]
    [MinLength(5, ErrorMessage = "Content must be at least 5 characters long.")]
    public string Content { get; set; } = string.Empty;
}