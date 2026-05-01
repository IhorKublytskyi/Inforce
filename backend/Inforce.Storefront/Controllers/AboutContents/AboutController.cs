using Inforce.DataProvider.Entities;
using Inforce.Services.AboutContents.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inforce.Storefront.Controllers.AboutContents;

[Route("about")]
public class AboutController : Controller
{
	private readonly IAboutService _aboutService;

	public AboutController(IAboutService aboutService)
	{
		_aboutService = aboutService;
	}

	[AllowAnonymous]
	[HttpGet]
	public async Task<IActionResult> Index(CancellationToken cancellationToken)
	{
		AboutContent? content = await _aboutService.GetContentAsync(cancellationToken);

		return View(content ?? new AboutContent { Text = "No description available yet.", UpdatedAt = DateTime.UtcNow });
	}

	[Authorize(Policy = nameof(PermissionType.AboutEdit))]
	[HttpPost]
	public async Task<IActionResult> Index(
		[FromForm] string text,
		CancellationToken cancellationToken)
	{
		await _aboutService.UpdateAsync(text, cancellationToken);

		return RedirectToAction(nameof(Index));
	}
}