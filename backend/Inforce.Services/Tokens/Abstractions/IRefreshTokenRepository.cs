using Inforce.DataProvider.Entities;

namespace Inforce.Services;

public interface IRefreshTokenRepository
{
	ValueTask CreateAsync(RefreshToken token, CancellationToken cancellationToken);
	ValueTask<RefreshToken?> GetByBodyAsync(string body, CancellationToken cancellationToken);
}