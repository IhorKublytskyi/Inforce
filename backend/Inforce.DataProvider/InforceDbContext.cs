using Inforce.DataProvider.Configurations;
using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Inforce.DataProvider;

public class InforceDbContext : DbContext
{
	private readonly AuthorizationOptions _authorizationOptions;

	public DbSet<User> Users { get; set; }

	public DbSet<ShortenUrl> ShortenUrls { get; set; }

	public DbSet<RefreshToken> RefreshTokens { get; set; }

	public DbSet<Role> Roles { get; set; }

	public DbSet<Permission> Permissions { get; set; }

	public DbSet<AboutContent> AboutContents { get; set; }

	public InforceDbContext(
		DbContextOptions<InforceDbContext> options,
		IOptions<AuthorizationOptions> authorizationOptions) : base(options)
	{
		_authorizationOptions = authorizationOptions.Value;
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder
			.HasSequence<long>("UrlHiloSequence", "core")
			.StartsAt(1000)
			.IncrementsBy(10);

		modelBuilder.ApplyConfiguration(new UserConfiguration());
		modelBuilder.ApplyConfiguration(new ShortenUrlConfiguration());
		modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
		modelBuilder.ApplyConfiguration(new RoleConfiguration());
		modelBuilder.ApplyConfiguration(new PermissionConfiguration());
		modelBuilder.ApplyConfiguration(new RolePermissionConfiguration(_authorizationOptions));
		modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
	}
}