using Inforce.DataProvider.Entities;

namespace Inforce.Services;

public interface IJwtTokenProvider
{
	string GenerateJwtToken(User? user);
}