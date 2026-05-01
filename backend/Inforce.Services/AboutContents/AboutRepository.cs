using Inforce.DataProvider;
using Inforce.DataProvider.Entities;
using Inforce.Services.AboutContents.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Inforce.Services.AboutContents;

public class AboutRepository : IAboutRepository
{
	private readonly InforceDbContext _dbContext;

	public AboutRepository(InforceDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async ValueTask<AboutContent?> GetAboutContentAsync(CancellationToken cancellationToken)
	{
		return await _dbContext.AboutContents
			.AsNoTracking()
			.FirstOrDefaultAsync(cancellationToken);
	}

	public async ValueTask UpdateAsync(string text, CancellationToken cancellationToken)
	{
		await _dbContext.AboutContents
			.Where(c => c.Id == 1)
			.ExecuteUpdateAsync(setPropertyCall =>
				setPropertyCall.SetProperty(p => p.Text, text), cancellationToken);
	}
}