namespace Inforce.DataProvider.Entities;

public class User
{
	public int Id { get; set; }

	public required string Login { get; set; }

	public required string Email { get; set; }

	public required string PasswordHash { get; set; }

	public DateTime CreatedAt { get; set; }

	// Nav props
	public ICollection<Role> Roles { get; set; } = [];
	public ICollection<ShortenUrl> ShortenUrls { get; set; } = [];
	public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}