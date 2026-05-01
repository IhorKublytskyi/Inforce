using Inforce.DataProvider.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Inforce.Storefront.Models.Infrastructure;

public class PermissionRequirement(
	IEnumerable<PermissionType> permissions) : IAuthorizationRequirement
{
	public IEnumerable<PermissionType> Permissions { get; set; } = permissions;
}