using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
	public void Configure(EntityTypeBuilder<Role> builder)
	{
		builder.ToTable("Roles", "auth");

		builder.HasKey(r => r.Id);

		builder
			.Property(r => r.Name)
			.HasColumnName("name")
			.HasMaxLength(100)
			.IsRequired();

		builder
			.HasMany(r => r.Permissions)
			.WithMany(p => p.Roles)
			.UsingEntity<RolePermission>(
				l => l.HasOne<Permission>().WithMany().HasForeignKey(r => r.PermissionId),
				r => r.HasOne<Role>().WithMany().HasForeignKey(l => l.RoleId));

		IEnumerable<Role> roles = Enum
			.GetValues<RoleType>()
			.Select(r => new Role
			{
				Id = (int) r,
				Name = r.ToString()
			});

		builder.HasData(roles);
	}
}