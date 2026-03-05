using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class UserRegisterDto
{
    [Required(ErrorMessage =  "Username is required.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage =  "Password is required.")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 20 characters.")]
    public string Password { get; set; } = string.Empty;
}