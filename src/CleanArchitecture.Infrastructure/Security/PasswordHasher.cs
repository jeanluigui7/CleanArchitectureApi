using System.Security.Cryptography;
namespace CleanArchitecture.Infrastructure.Security;
public static class PasswordHasher
{
    public static (string hash,string salt,int iterations) Hash(string password,int iterations=100_000)
    {
        byte[] salt=RandomNumberGenerator.GetBytes(16);
        using var pbkdf2=new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var hash=pbkdf2.GetBytes(32);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt), iterations);
    }
    public static bool Verify(string password,string base64Hash,string base64Salt,int iterations)
    {
        var salt=Convert.FromBase64String(base64Salt);
        using var pbkdf2=new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var hash=pbkdf2.GetBytes(32);
        return Convert.ToBase64String(hash)==base64Hash;
    }
}
