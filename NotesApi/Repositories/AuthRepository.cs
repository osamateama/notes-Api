using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Repositories;

public class AuthRepository(AppDbContext context, IConfiguration config) : IAuthRepository
{
    public async Task<User> Register(User user, string password, CancellationToken ct)
    {
        using var hmac = new HMACSHA512();
        user.PasswordSalt = hmac.Key;
        user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        await context.Users.AddAsync(user, ct);
        await context.SaveChangesAsync(ct);
        return user;
    }

    public async Task<(string Token, string RefreshToken)> Login(string username, string password, CancellationToken ct)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        if (user == null || !VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))
            return (null!, null!);

        var token = CreateToken(user);
        var refreshToken = GenerateRefreshToken();

        SetRefreshToken(user, refreshToken);
        await context.SaveChangesAsync(ct);

        return (token, refreshToken.Token);
    }

    public async Task<(string Token, string RefreshToken)> RefreshToken(string oldRefreshToken, CancellationToken ct)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.RefreshToken == oldRefreshToken, ct);
        
        if (user == null || user.TokenExpires < DateTime.UtcNow)
            return (null!, null!);

        var token = CreateToken(user);
        var newRefreshToken = GenerateRefreshToken();
        
        SetRefreshToken(user, newRefreshToken);
        await context.SaveChangesAsync(ct);

        return (token, newRefreshToken.Token);
    }

    public async Task<bool> UserExists(string username, CancellationToken ct)
    {
        return await context.Users.AnyAsync(x => x.Username == username, ct);
    }


    private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
    {
        using var hmac = new HMACSHA512(storedSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(storedHash);
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim> {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetSection("AppSettings:Token").Value!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(15), 
            SigningCredentials = creds
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }

    private RefreshTokenModel GenerateRefreshToken()
    {
        return new RefreshTokenModel {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            Expires = DateTime.UtcNow.AddDays(7), 
            Created = DateTime.UtcNow
        };
    }

    private void SetRefreshToken(User user, RefreshTokenModel newRefreshToken)
    {
        user.RefreshToken = newRefreshToken.Token;
        user.TokenCreated = newRefreshToken.Created;
        user.TokenExpires = newRefreshToken.Expires;
    }
}

public class RefreshTokenModel {
    public string Token { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public DateTime Expires { get; set; }
}