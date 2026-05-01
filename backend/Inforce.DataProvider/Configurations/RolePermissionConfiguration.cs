using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
	private readonly AuthorizationOptions _authorizationOptions;

	public RolePermissionConfiguration(AuthorizationOptions options)
	{
		_authorizationOptions = options;
	}

	public void Configure(EntityTypeBuilder<RolePermission> builder)
	{
		builder.HasKey(rp => new
		{
			rp.RoleId,
			rp.PermissionId
		});

		builder.HasData(ParseRolePermissions());
	}

	private List<RolePermission> ParseRolePermissions()
	{
		return _authorizationOptions.RolePermissions
			.SelectMany(rp => rp.Permissions
				.Select(p => new RolePermission
				{
					RoleId = (int) Enum.Parse<RoleType>(rp.Role),
					PermissionId = (int) Enum.Parse<PermissionType>(p)
				}))
			.ToList();
	}
}