using Inforce.DataProvider.Entities;
using Inforce.Services.AboutContents.Abstractions;

namespace Inforce.Services.AboutContents;

public class AboutService : IAboutService
{
	private readonly IAboutRepository _repository;

	public AboutService(IAboutRepository repository)
	{
		_repository = repository;
	}

	public async ValueTask<AboutContent?> GetContentAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _repository.GetAboutContentAsync(cancellationToken);
	}

	public async ValueTask UpdateAsync(string text, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		await _repository.UpdateAsync(text, cancellationToken);
	}
}