using BCryptNet = BCrypt.Net.BCrypt;
using FunerariaBackend.Domain.Interfaces;

namespace FunerariaBackend.Infrastructure.Auth;

public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCryptNet.HashPassword(password);
    }

    public bool Verificar(string password, string hash)
    {
        return BCryptNet.Verify(password, hash);
    }
}