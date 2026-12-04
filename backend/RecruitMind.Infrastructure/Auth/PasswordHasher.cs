using RecruitMind.Application.Interfaces;

namespace RecruitMind.Infrastructure.Auth;

public class PasswordHasher : IPasswordHasher
{
    public string GerarHash(string senha)
    {
        return BCrypt.Net.BCrypt.HashPassword(senha);
    }

    public bool Verificar(string senha, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(senha, hash);
    }
}
