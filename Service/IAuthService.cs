namespace OnlineExamSystem.Service
{
    public interface IAuthService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
        string GenerateJwtToken(int userId, string email, string role);
    }
}
