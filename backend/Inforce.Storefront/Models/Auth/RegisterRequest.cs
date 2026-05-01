namespace Inforce.Storefront.Models.Auth;

public class RegisterRequest
{
	public string? Login { get; set; }
	public string? Email { get; set; }
	public string? Password { get; set; }
}