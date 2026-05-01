namespace Inforce.Services.ShortenUrls.Abstraction;

public interface IUrlCache
{
	ValueTask<string?> TryGetShortenUrlAsync(string longUrl, CancellationToken cancellationToken);
	ValueTask<string?> TryGetLongUrlAsync(string token, CancellationToken cancellationToken);

	ValueTask SetPairAsync(string longUrl,
		string token,
		CancellationToken cancellationToken);
}