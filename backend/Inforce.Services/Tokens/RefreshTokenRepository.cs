using Inforce.DataProvider;
using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inforce.Services.Tokens;

public class RefreshTokenRepository : IRefreshTokenRepository
{
	private readonly InforceDbContext _dbContext;

	public RefreshTokenRepository(InforceDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async ValueTask CreateAsync(RefreshToken token, CancellationToken cancellationToken)
	{
		await _dbContext.RefreshTokens.AddAsync(token, cancellationToken);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}

	public async ValueTask<RefreshToken?> GetByBodyAsync(string body, CancellationToken cancellationToken)
	{
		return await _dbContext.RefreshTokens
			.AsNoTracking()
			.Include(t => t.User)
			.FirstOrDefaultAsync(t => t.Body == body, cancellationToken);
	}
}