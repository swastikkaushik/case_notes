using NotesApi.Data;
using NotesApi.DTOs;
using NotesApi.Models;
using NotesApi.Services.Interfaces;

namespace NotesApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    // REGISTER
    public async Task<string?> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.ToLower();

        var exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
            return null;

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return GenerateToken(user);
    }

    // LOGIN
    public async Task<string?> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.ToLower();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return null;

        var isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!isValid)
            return null;

        return GenerateToken(user);
    }

    // SIMPLE TOKEN (no helper for now)
    private string GenerateToken(User user)
    {
        return "fake-jwt-token-for-now"; // we will improve later
    }
}