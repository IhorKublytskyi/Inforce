using Inforce.DataProvider.Entities;
using Inforce.Services.Users.Abstractions;

namespace Inforce.Services.Users;

public class UserService : IUserService
{
	private readonly IUserRepository _userRepository;

	public UserService(IUserRepository userRepository)
	{
		_userRepository = userRepository;
	}

	public async ValueTask CreateAsync(User user, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		await _userRepository.CreateAsync(user, cancellationToken);
	}

	public async ValueTask<User?> GetByLoginAsync(string login, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _userRepository.GetByLoginAsync(login, cancellationToken);
	}

	public async ValueTask<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _userRepository.GetByEmailAsync(email, cancellationToken);
	}

	public async ValueTask<HashSet<PermissionType>> GetPermissionsAsync(int id, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await _userRepository.GetPermissionsAsync(id, cancellationToken);
	}
}