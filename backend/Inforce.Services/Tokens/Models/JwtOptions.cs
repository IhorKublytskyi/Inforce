namespace Inforce.Services.Tokens.Models;

public class JwtOptions
{
	public string? SecretKey { get; set; }
	public int ExpirationInHours { get; set; }
	public int RefreshTokenExpirationInDays { get; set; }
	public string? Issuer { get; set; }
	public string? Audience { get; set; }
}