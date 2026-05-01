using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
	public void Configure(EntityTypeBuilder<Permission> builder)
	{
		builder.ToTable("Permissions", "auth");

		builder.HasKey(p => p.Id);

		builder
			.Property(p => p.Name)
			.HasColumnName("name")
			.HasMaxLength(100)
			.IsRequired();

		IEnumerable<Permission> permissions = Enum
			.GetValues<PermissionType>()
			.Select(p => new Permission
			{
				Id = (int) p,
				Name = p.ToString()
			});

		builder.HasData(permissions);
	}
}