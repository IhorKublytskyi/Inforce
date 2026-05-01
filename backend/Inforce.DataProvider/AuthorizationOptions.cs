using Inforce.DataProvider.Entities;

namespace Inforce.DataProvider;

public record AuthorizationOptions
{
	public RolePermissions[] RolePermissions { get; set; } = [];

	public static AuthorizationOptions GetDefault() => new()
	{
		RolePermissions =
		[
			new RolePermissions
			{
				Role = "Admin",
				Permissions = ["UrlRead", "UrlCreate", "UrlViewDetails", "UrlDelete", "AboutEdit"]
			},
			new RolePermissions
			{
				Role = "User",
				Permissions = ["UrlRead", "UrlCreate", "UrlViewDetails", "UrlDeleteOwn"]
			}
		]
	};
}