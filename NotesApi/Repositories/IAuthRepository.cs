using NotesApi.Models;

namespace NotesApi.Repositories;

public interface IAuthRepository
{
    Task<User> Register(User user, string password, CancellationToken ct);
    Task<(string Token, string RefreshToken)> Login(string username, string password, CancellationToken ct);
    Task<bool> UserExists(string username, CancellationToken ct);
    Task<(string Token, string RefreshToken)> RefreshToken(string oldRefreshToken, CancellationToken ct);
}