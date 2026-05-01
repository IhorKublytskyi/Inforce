using System.Security.Cryptography;
using Inforce.DataProvider.Entities;
using Inforce.Services.Tokens.Models;
using Microsoft.Extensions.Options;

namespace Inforce.Services.Tokens;

public class TokenService : ITokenService
{
	private readonly IRefreshTokenRepository _repository;
	private readonly IJwtTokenProvider _jwtTokenProvider;
	private readonly JwtOptions _options;

	public TokenService(IRefreshTokenRepository repository,
		IOptions<JwtOptions> options,
		IJwtTokenProvider jwtTokenProvider)
	{
		_repository = repository;
		_jwtTokenProvider = jwtTokenProvider;
		_options = options.Value;
	}

	public async ValueTask<RefreshToken> GenerateRefreshTokenAsync(User? user, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		if (user is null)
		{
			throw new ArgumentNullException(nameof(user));
		}

		RefreshToken refreshToken = new()
		{
			UserId = user.Id,
			Body = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
			ExpiresAt = DateTime.UtcNow.AddDays(_options.RefreshTokenExpirationInDays)
		};

		await _repository.CreateAsync(refreshToken, cancellationToken);

		return refreshToken;
	}

	public async ValueTask<TokensModel> RotateTokenAsync(string tokenBody, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(tokenBody))
		{
			throw new ArgumentNullException(nameof(tokenBody));
		}

		RefreshToken? existingToken = await _repository.GetByBodyAsync(tokenBody, cancellationToken);

		if (existingToken is null || existingToken.IsExpired)
		{
			throw new ApplicationException("Invalid refresh token.");
		}

		existingToken.RevokedAt = DateTime.UtcNow;

		string accessToken = _jwtTokenProvider.GenerateJwtToken(existingToken.User);
		RefreshToken refreshToken = await GenerateRefreshTokenAsync(existingToken.User, cancellationToken);

		return new TokensModel(accessToken, refreshToken.Body);
	}

	public async ValueTask<RefreshToken?> GetByBodyAsync(string body, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _repository.GetByBodyAsync(body, cancellationToken);
	}
}