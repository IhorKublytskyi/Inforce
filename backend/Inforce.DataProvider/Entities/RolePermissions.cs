namespace Inforce.DataProvider.Entities;

public class RolePermissions
{
	public required string Role { get; set; }

	public string[] Permissions { get; set; } = [];
}