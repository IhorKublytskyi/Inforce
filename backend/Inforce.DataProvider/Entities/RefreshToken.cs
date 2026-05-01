namespace Inforce.DataProvider.Entities;

public class RefreshToken
{
	public int Id { get; set; }

	public required string Body { get; set; }

	public required DateTime ExpiresAt { get; set; }

	public DateTime? RevokedAt { get; set; }

	public bool IsExpired => ExpiresAt <= DateTime.Now;

	public bool IsActive => RevokedAt is null && IsExpired is false;

	public int UserId { get; set; }

	public User? User { get; set; }
}