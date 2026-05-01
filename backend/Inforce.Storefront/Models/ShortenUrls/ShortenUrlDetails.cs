using Inforce.DataProvider.Entities;

namespace Inforce.Storefront.Models.ShortenUrls;

public record ShortenUrlDetails
{
	public long Id { get; set; }

	public string? Token { get; set; }

	public string? ShortUrl { get; set; }

	public string? LongUrl { get; set; }

	public DateTime CreatedAt { get; set; }

	public int CreatedById { get; set; }

	public string? UserLogin { get; set; }

	public static ShortenUrlDetails FromShortenUrl(ShortenUrl shortenUrl, string? baseUrl = null)
	{
		return new ShortenUrlDetails
		{
			Id = shortenUrl.Id,
			Token = shortenUrl.Token,
			ShortUrl = baseUrl is not null ? $"{baseUrl}/api/{shortenUrl.Token}" : shortenUrl.Token,
			LongUrl = shortenUrl.LongUrl,
			CreatedAt = shortenUrl.CreatedAt,
			CreatedById = shortenUrl.CreatedById,
			UserLogin = shortenUrl.User?.Login
		};
	}
}