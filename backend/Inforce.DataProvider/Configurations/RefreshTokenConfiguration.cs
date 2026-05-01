using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
	public void Configure(EntityTypeBuilder<RefreshToken> builder)
	{
		builder.ToTable("RefreshTokens", "auth");

		builder.HasKey(rt => rt.Id);

		builder
			.Property(rt => rt.Body)
			.HasMaxLength(200);

		builder.Property(rt => rt.ExpiresAt)
			.HasColumnName("expires_at")
			.HasColumnType("datetime2")
			.HasDefaultValueSql("DATEADD(day, 7, GETUTCDATE())")
			.IsRequired();

		builder.Property(rt => rt.RevokedAt)
			.HasColumnName("revoked_at")
			.HasColumnType("datetime2")
			.IsRequired(false);

		builder
			.HasOne(rt => rt.User)
			.WithMany(u => u.RefreshTokens)
			.HasForeignKey(rt => rt.UserId);

		builder
			.HasIndex(rt => rt.Body, "IX_RefreshTokens_Body_Unique")
			.IsUnique();
	}
}