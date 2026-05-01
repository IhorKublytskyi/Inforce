using System.Security.Claims;
using System.Text;
using Inforce.DataProvider.Entities;
using Inforce.Services.Tokens.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Inforce.Services.Tokens;

public class JwtTokenProvider : IJwtTokenProvider
{
	private readonly JwtOptions _options;

	public JwtTokenProvider(
		IOptions<JwtOptions> options)
	{
		_options = options.Value;
	}

	public string GenerateJwtToken(User? user)
	{
		if (user is null)
		{
			throw new ArgumentNullException(nameof(user));
		}

		string? secretKey = _options.SecretKey;

		if (secretKey is null)
		{
			throw new ArgumentNullException(nameof(secretKey));
		}

		SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(secretKey));

		SigningCredentials credentials = new(securityKey, SecurityAlgorithms.HmacSha256);

		List<Claim> claims = new()
		{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Email, user.Email),
			new Claim("login", user.Login)
		};

		foreach (Role role in user.Roles)
		{
			claims.Add(new Claim("role", role.Name));

			foreach (Permission permission in role.Permissions)
			{
				claims.Add(new Claim("permission", permission.Name));
			}
		}

		SecurityTokenDescriptor securityTokenDescriptor = new()
		{
			Subject = new ClaimsIdentity(claims),
			Expires = DateTime.UtcNow.AddHours(_options.ExpirationInHours),
			SigningCredentials = credentials,
			Issuer = _options.Issuer,
			Audience = _options.Audience
		};

		JsonWebTokenHandler jwtHandler = new();

		string token = jwtHandler.CreateToken(securityTokenDescriptor);

		return token;
	}
}