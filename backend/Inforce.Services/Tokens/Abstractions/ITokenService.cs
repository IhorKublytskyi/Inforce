using Inforce.DataProvider.Entities;
using Inforce.Services.Tokens.Models;

namespace Inforce.Services;

public interface ITokenService
{
	ValueTask<RefreshToken> GenerateRefreshTokenAsync(User? user, CancellationToken cancellationToken);
	ValueTask<TokensModel> RotateTokenAsync(string tokenBody, CancellationToken cancellationToken);
	ValueTask<RefreshToken?> GetByBodyAsync(string body, CancellationToken cancellationToken);
}