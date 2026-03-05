using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthRepository authRepo) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRegisterDto request, CancellationToken ct)
    {
        if (await authRepo.UserExists(request.Username, ct))
            return BadRequest("Username already exists.");

        var user = new User { Username = request.Username };
        var createdUser = await authRepo.Register(user, request.Password, ct);

        return Ok(createdUser);
    }

    [HttpPost("login")]
    public async Task<ActionResult<object>> Login(UserRegisterDto request, CancellationToken ct)
    {
        var (token, refreshToken) = await authRepo.Login(request.Username, request.Password, ct);

        if (token == null)
            return Unauthorized("Wrong username or password.");

        return Ok(new { token, refreshToken });
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<object>> RefreshToken([FromBody] string refreshToken, CancellationToken ct)
    {
        var (newToken, newRefreshToken) = await authRepo.RefreshToken(refreshToken, ct);

        if (newToken == null)
            return Unauthorized("Invalid or expired refresh token.");

        return Ok(new { token = newToken, refreshToken = newRefreshToken });
    }
}