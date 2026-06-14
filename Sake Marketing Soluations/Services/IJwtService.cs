namespace Sake_Marketing_Soluations.Services
{
    public interface IJwtService
    {
        string GenerateToken(string email);
    }
}
