using Inforce.DataProvider.Entities;
using Inforce.Services.ShortenUrls.Abstraction;
using Inforce.Services.ShortenUrls.Exceptions;

namespace Inforce.Services.ShortenUrls;

public class ShortenUrlService : IShortenUrlService
{
	private readonly IUrlCache _cache;
	private readonly IShortenUrlRepository _repository;

	public ShortenUrlService(IUrlCache cache,
		IShortenUrlRepository repository)
	{
		_cache = cache;
		_repository = repository;
	}

	public async ValueTask<string> ShortenUrlAsync(string longUrl,
		int userId,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		string? cachedToken = await _cache.TryGetShortenUrlAsync(longUrl, cancellationToken);

		if (string.IsNullOrWhiteSpace(cachedToken) is false)
		{
			throw new DuplicateException("This URL already exists.");
		}

		ShortenUrl? existingShortenUrl = await _repository.GetByLongUrlAsync(longUrl, cancellationToken);

		if (existingShortenUrl is not null)
		{
			throw new DuplicateException("This URL already exists.");
		}

		ShortenUrl shortenUrl = new()
		{
			LongUrl = longUrl,
			CreatedAt = DateTime.UtcNow,
			CreatedById = userId
		};

		await _repository.CreateAsync(shortenUrl, cancellationToken);

		await _cache.SetPairAsync(longUrl, shortenUrl.Token, cancellationToken);

		return shortenUrl.Token;
	}

	public async ValueTask<string> GetLongUrlByTokenAsync(string token, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		string? cachedLongUrl = await _cache.TryGetLongUrlAsync(token, cancellationToken);

		if (cachedLongUrl is not null)
		{
			return cachedLongUrl;
		}

		ShortenUrl? shortenUrl = await _repository.GetByTokenAsync(token, cancellationToken);

		if (shortenUrl is null)
		{
			throw new NotFoundException($"Long URL for {token} not found.");
		}

		await _cache.SetPairAsync(shortenUrl.LongUrl, shortenUrl.Token, cancellationToken);

		return shortenUrl.LongUrl;
	}

	public async ValueTask<PagedResult<ShortenUrl>> GetAllAsync(Pagination pagination,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _repository.GetAllAsync(pagination, cancellationToken);
	}

	public async ValueTask<ShortenUrl?> GetByIdAsync(long id, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _repository.GetByIdAsync(id, cancellationToken);
	}

	public async ValueTask DeleteAsync(long id, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		await _repository.DeleteAsync(id, cancellationToken);
	}
}