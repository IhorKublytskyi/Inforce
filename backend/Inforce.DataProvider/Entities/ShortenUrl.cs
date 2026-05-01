namespace Inforce.DataProvider.Entities;

public class ShortenUrl
{
	public long Id { get; set; }

	public string Token { get; set; }

	public required string LongUrl { get; set; }

	public DateTime CreatedAt { get; set; }

	public required int CreatedById { get; set; }

	public User? User { get; set; }
}