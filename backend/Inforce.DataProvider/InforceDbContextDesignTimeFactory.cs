using Inforce.DataProvider.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Options;

namespace Inforce.DataProvider;

public class InforceDbContextDesignTimeFactory : IDesignTimeDbContextFactory<InforceDbContext>
{
	public InforceDbContext CreateDbContext(string[] args)
	{
		DbContextOptionsBuilder<InforceDbContext> optionsBuilder = new();

		AuthorizationOptions authOptions = AuthorizationOptions.GetDefault();

		IOptions<AuthorizationOptions> optionsWrapper = Options.Create(authOptions);

		optionsBuilder.UseSqlServer(
			"Server=localhost,1433;Database=Inforce;User Id=sa;Password=_;TrustServerCertificate=True;");

		return new InforceDbContext(optionsBuilder.Options, optionsWrapper);
	}
}