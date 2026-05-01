using Inforce.DataProvider.Entities;

namespace Inforce.Services.AboutContents.Abstractions;

public interface IAboutRepository
{
	ValueTask<AboutContent?> GetAboutContentAsync(CancellationToken cancellationToken);
	ValueTask UpdateAsync(string text, CancellationToken cancellationToken);
}