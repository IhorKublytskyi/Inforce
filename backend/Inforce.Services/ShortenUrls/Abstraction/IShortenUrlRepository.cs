using Inforce.DataProvider.Entities;

namespace Inforce.Services.ShortenUrls.Abstraction;

public interface IShortenUrlRepository
{
	ValueTask<ShortenUrl?> GetByLongUrlAsync(
		string longUrl,
		CancellationToken cancellationToken);

	ValueTask CreateAsync(
		ShortenUrl shortenUrl,
		CancellationToken cancellationToken);

	ValueTask<ShortenUrl?> GetByTokenAsync(string token, CancellationToken cancellationToken);

	ValueTask<PagedResult<ShortenUrl>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken);

	ValueTask<ShortenUrl?> GetByIdAsync(long id, CancellationToken cancellationToken);

	ValueTask DeleteAsync(long id, CancellationToken cancellationToken);
}