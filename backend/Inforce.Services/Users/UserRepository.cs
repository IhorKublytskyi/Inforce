using Inforce.DataProvider;
using Inforce.DataProvider.Entities;
using Inforce.Services.Users.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Inforce.Services.Users;

public class UserRepository : IUserRepository
{
	private readonly InforceDbContext _dbContext;

	public UserRepository(InforceDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async ValueTask CreateAsync(User user, CancellationToken cancellationToken)
	{
		Role? defaultRole = await _dbContext.Roles.FindAsync([(int) RoleType.User], cancellationToken);

		if (defaultRole is not null)
		{
			user.Roles.Add(defaultRole);
		}

		await _dbContext.Users.AddAsync(user, cancellationToken);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}

	public async ValueTask<User?> GetByLoginAsync(string login, CancellationToken cancellationToken)
	{
		return await _dbContext.Users
			.AsNoTracking()
			.Include(u => u.Roles)
			.ThenInclude(r => r.Permissions)
			.FirstOrDefaultAsync(u => u.Login == login, cancellationToken);
	}

	public async ValueTask<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
	{
		return await _dbContext.Users
			.AsNoTracking()
			.Include(u => u.Roles)
			.ThenInclude(r => r.Permissions)
			.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
	}

	public async ValueTask<HashSet<PermissionType>> GetPermissionsAsync(int id, CancellationToken cancellationToken)
	{
		ICollection<Role>[] roles = await _dbContext.Users
			.AsNoTracking()
			.Include(u => u.Roles)
			.ThenInclude(r => r.Permissions)
			.Where(u => u.Id == id)
			.Select(u => u.Roles)
			.ToArrayAsync(cancellationToken);

		return roles
			.SelectMany(r => r)
			.SelectMany(r => r.Permissions)
			.Select(p => (PermissionType) p.Id)
			.ToHashSet();
	}
}