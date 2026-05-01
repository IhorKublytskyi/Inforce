using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inforce.DataProvider.Configurations;

public class ShortenUrlConfiguration : IEntityTypeConfiguration<ShortenUrl>
{
	public void Configure(EntityTypeBuilder<ShortenUrl> builder)
	{
		builder.ToTable("ShortenUrls", "core");

		builder.HasKey(su => su.Id);

		builder
			.Property(su => su.Id)
			.UseHiLo("UrlHiloSequence", "core");

		//TODO: Remove hardcoded value for max length.
		builder
			.Property(su => su.Token)
			.HasColumnName("token")
			.HasMaxLength(11)
			.IsRequired();

		builder
			.Property(su => su.LongUrl)
			.HasColumnName("long_url")
			.HasMaxLength(2048)
			.IsRequired();

		builder.Property(su => su.CreatedAt)
			.HasColumnName("created_at")
			.HasDefaultValueSql("GETUTCDATE()")
			.IsRequired();

		builder
			.Property(su => su.CreatedById)
			.HasColumnName("created_by_id")
			.IsRequired();

		//IX's
		builder
			.HasIndex(su => su.Token, "IX_Token_Unique")
			.IsUnique();

		builder
			.HasIndex(su => su.CreatedById, "IX_CreatedById");

		builder
			.HasIndex(su => su.LongUrl, "IX_LongUrl_Unique")
			.IsUnique();

		builder.HasIndex(su => su.CreatedAt, "IX_CreatedAt");
	}
}