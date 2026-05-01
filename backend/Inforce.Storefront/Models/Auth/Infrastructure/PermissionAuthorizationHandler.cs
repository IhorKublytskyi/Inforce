using Inforce.DataProvider.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Inforce.Storefront.Models.Infrastructure;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
	protected override Task HandleRequirementAsync(
		AuthorizationHandlerContext context,
		PermissionRequirement requirement)
	{
		IEnumerable<string> userPermissions = context.User.Claims
			.Where(c => c.Type == "permission")
			.Select(c => c.Value);

		foreach (PermissionType requiredPermission in requirement.Permissions)
		{
			if (userPermissions.Contains(requiredPermission.ToString()))
			{
				context.Succeed(requirement);

				return Task.CompletedTask;
			}
		}

		return Task.CompletedTask;
	}
}