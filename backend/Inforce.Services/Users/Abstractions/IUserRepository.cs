using Inforce.DataProvider.Entities;

namespace Inforce.Services.Users.Abstractions;

public interface IUserRepository
{
	ValueTask CreateAsync(User user, CancellationToken cancellationToken);
	ValueTask<User?> GetByLoginAsync(string login, CancellationToken cancellationToken);
	ValueTask<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
	ValueTask<HashSet<PermissionType>> GetPermissionsAsync(int id, CancellationToken cancellationToken);
}