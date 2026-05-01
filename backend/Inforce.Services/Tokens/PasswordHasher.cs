namespace Inforce.Services.Tokens;

public class PasswordHasher : IPasswordHasher
{
	public string HashPassword(string password)
	{
		if (string.IsNullOrWhiteSpace(password))
		{
			throw new ArgumentNullException(nameof(password));
		}

		return BCrypt.Net.BCrypt.EnhancedHashPassword(password);
	}

	public bool VerifyHashedPassword(string hashedPassword, string password)
	{
		return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
	}
}