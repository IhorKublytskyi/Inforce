using Inforce.DataProvider.Entities;

namespace Inforce.Services.AboutContents.Abstractions;

public interface IAboutService
{
	ValueTask<AboutContent?> GetContentAsync(CancellationToken cancellationToken);

	ValueTask UpdateAsync(string text, CancellationToken cancellationToken);
}