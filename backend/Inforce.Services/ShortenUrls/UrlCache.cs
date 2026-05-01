using Inforce.Services.ShortenUrls.Abstraction;
using Microsoft.Extensions.Caching.Distributed;

namespace Inforce.Services.ShortenUrls;

public class UrlCache : IUrlCache
{
	private const string ShortenUrlKey = "token:";
	private const string LongUrlKey = "url:";

	private readonly IDistributedCache _distributedCache;

	public UrlCache(
		IDistributedCache distributedCache)
	{
		_distributedCache = distributedCache;
	}

	public async ValueTask<string?> TryGetShortenUrlAsync(string longUrl, CancellationToken cancellationToken)
	{
		string key = $"{LongUrlKey}{longUrl}";

		return await _distributedCache.GetStringAsync(key, cancellationToken);
	}

	public async ValueTask<string?> TryGetLongUrlAsync(string token, CancellationToken cancellationToken)
	{
		string key = $"{ShortenUrlKey}{token}";

		return await _distributedCache.GetStringAsync(key, cancellationToken);
	}

	public async ValueTask SetPairAsync(string longUrl,
		string token,
		CancellationToken cancellationToken)
	{
		string shortenUrlKey = $"{LongUrlKey}{longUrl}";
		string longUrlKey = $"{ShortenUrlKey}{token}";

		await _distributedCache.SetStringAsync(shortenUrlKey, token, cancellationToken);
		await _distributedCache.SetStringAsync(longUrlKey, longUrl, cancellationToken);
	}
}