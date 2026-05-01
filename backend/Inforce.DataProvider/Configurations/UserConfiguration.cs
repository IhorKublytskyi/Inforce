using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.ToTable("Users", "core");

		builder.HasKey(u => u.Id);

		builder
			.Property(u => u.Login)
			.HasColumnName("login")
			.HasMaxLength(100)
			.IsRequired();

		builder
			.Property(u => u.Email)
			.HasColumnName("email")
			.HasMaxLength(100)
			.IsRequired();

		builder
			.Property(u => u.PasswordHash)
			.HasColumnName("password_hash")
			.HasMaxLength(512)
			.IsRequired();

		builder
			.Property(u => u.CreatedAt)
			.HasColumnName("created_at")
			.HasColumnType("datetime2")
			.HasDefaultValueSql("GETUTCDATE()")
			.IsRequired();

		builder
			.HasMany(u => u.Roles)
			.WithMany(r => r.Users)
			.UsingEntity<UserRole>(
				l => l.HasOne<Role>().WithMany().HasForeignKey(r => r.RoleId).OnDelete(DeleteBehavior.Cascade),
				r => r.HasOne<User>().WithMany().HasForeignKey(l => l.UserId));

		builder
			.HasMany(u => u.ShortenUrls)
			.WithOne(su => su.User)
			.HasForeignKey(su => su.CreatedById)
			.OnDelete(DeleteBehavior.Cascade);

		//IX's
		builder
			.HasIndex(u => u.Email, "IX_Email_Unique")
			.IsUnique();

		builder
			.HasIndex(u => u.Login, "IX_Login_Unique")
			.IsUnique();
	}
}