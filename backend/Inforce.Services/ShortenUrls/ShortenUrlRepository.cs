using Inforce.DataProvider;
using Inforce.DataProvider.Entities;
using Inforce.Services.ShortenUrls.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Inforce.Services.ShortenUrls;

public class ShortenUrlRepository : IShortenUrlRepository
{
	private readonly InforceDbContext _dbContext;
	private readonly IBase62Converter _base62Converter;

	public ShortenUrlRepository(
		InforceDbContext dbContext,
		IBase62Converter base62Converter)
	{
		_dbContext = dbContext;
		_base62Converter = base62Converter;
	}

	public async ValueTask<ShortenUrl?> GetByLongUrlAsync(
		string longUrl,
		CancellationToken cancellationToken)
	{
		return await _dbContext.ShortenUrls
			.AsNoTracking()
			.FirstOrDefaultAsync(s => s.LongUrl == longUrl, cancellationToken);
	}

	public async ValueTask CreateAsync(ShortenUrl shortenUrl, CancellationToken cancellationToken)
	{
		await _dbContext.ShortenUrls.AddAsync(shortenUrl, cancellationToken);

		shortenUrl.Token = _base62Converter.ConvertDecimalToBase62(shortenUrl.Id);

		await _dbContext.SaveChangesAsync(cancellationToken);
	}

	public async ValueTask<ShortenUrl?> GetByTokenAsync(string token, CancellationToken cancellationToken)
	{
		return await _dbContext.ShortenUrls
			.AsNoTracking()
			.FirstOrDefaultAsync(s => s.Token == token, cancellationToken);
	}

	public async ValueTask<PagedResult<ShortenUrl>> GetAllAsync(Pagination pagination,
		CancellationToken cancellationToken)
	{
		IOrderedQueryable<ShortenUrl> query = _dbContext.ShortenUrls
			.AsNoTracking()
			.OrderByDescending(s => s.CreatedAt);

		int totalCount = await query.CountAsync(cancellationToken);

		List<ShortenUrl> items = await query
			.Skip(pagination.Skip)
			.Take(pagination.PageSize)
			.Select(s => new ShortenUrl
			{
				Id = s.Id,
				CreatedAt = s.CreatedAt,
				LongUrl = s.LongUrl,
				CreatedById = s.CreatedById,
				Token = s.Token
			})
			.ToListAsync(cancellationToken);

		return new PagedResult<ShortenUrl>
		{
			Items = items,
			TotalCount = totalCount
		};
	}

	public async ValueTask<ShortenUrl?> GetByIdAsync(long id, CancellationToken cancellationToken)
	{
		return await _dbContext.ShortenUrls
			.AsNoTracking()
			.Include(u => u.User)
			.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
	}

	public async ValueTask DeleteAsync(long id, CancellationToken cancellationToken)
	{
		await _dbContext.ShortenUrls
			.Where(s => s.Id == id)
			.ExecuteDeleteAsync(cancellationToken);
	}
}