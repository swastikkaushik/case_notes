using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace NotesApi.Helpers;

public static class JwtKeyHelper
{
    public static SymmetricSecurityKey GetSigningKey(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var keyBytes = Encoding.UTF8.GetBytes(key);
        if (keyBytes.Length < 32)
            keyBytes = SHA256.HashData(keyBytes);

        return new SymmetricSecurityKey(keyBytes);
    }
}
