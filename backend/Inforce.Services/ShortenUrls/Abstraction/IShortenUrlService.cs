using Inforce.DataProvider.Entities;

namespace Inforce.Services.ShortenUrls.Abstraction;

public interface IShortenUrlService
{
	ValueTask<string> ShortenUrlAsync(string longUrl,
		int userId,
		CancellationToken cancellationToken);

	ValueTask<string> GetLongUrlByTokenAsync(string token, CancellationToken cancellationToken);

	ValueTask<PagedResult<ShortenUrl>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken);

	ValueTask<ShortenUrl?> GetByIdAsync(long id, CancellationToken cancellationToken);

	ValueTask DeleteAsync(long id, CancellationToken cancellationToken);
}