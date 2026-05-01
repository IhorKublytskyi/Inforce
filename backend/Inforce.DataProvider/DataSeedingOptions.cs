namespace Inforce.DataProvider;

public class DataSeedingOptions
{
	public UserSeed Admin { get; set; } = new();
	public UserSeed User { get; set; } = new();
}

public class UserSeed
{
	public string Login { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Password { get; set; } = string.Empty;
	public string Role { get; set; } = string.Empty;
}