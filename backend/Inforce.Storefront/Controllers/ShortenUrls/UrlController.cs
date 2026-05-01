using System.Security.Claims;
using FluentValidation;
using FluentValidation.Results;
using Inforce.DataProvider.Entities;
using Inforce.Services.ShortenUrls.Abstraction;
using Inforce.Storefront.Models.ShortenUrls;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inforce.Storefront.Controllers.ShortenUrls;

[ApiController]
[Route("/api")]
public class UrlController : ControllerBase
{
	private readonly IValidator<ShortenUrlRequest> _shortenUrlValidator;
	private readonly IValidator<Pagination> _paginationValidator;
	private readonly IShortenUrlService _service;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public UrlController(
		IValidator<ShortenUrlRequest> shortenUrlValidator,
		IShortenUrlService service,
		IHttpContextAccessor httpContextAccessor,
		IValidator<Pagination> paginationValidator)
	{
		_shortenUrlValidator = shortenUrlValidator;
		_service = service;
		_httpContextAccessor = httpContextAccessor;
		_paginationValidator = paginationValidator;
	}

	[Authorize(Policy = nameof(PermissionType.UrlCreate))]
	[HttpPost("shorten")]
	public async Task<IActionResult> Shorten(
		[FromBody] ShortenUrlRequest request,
		CancellationToken cancellationToken)
	{
		ValidationResult? validationResult = await _shortenUrlValidator.ValidateAsync(request, cancellationToken);

		if (validationResult.IsValid is false)
		{
			return BadRequest(validationResult.Errors);
		}

		string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

		if (string.IsNullOrWhiteSpace(userId) || int.TryParse(userId, out int id) is false)
		{
			return BadRequest("User is not authenticated");
		}

		string token = await _service.ShortenUrlAsync(request.Url, id, cancellationToken);

		return Ok("Url has been successfully shortened.");
	}

	[HttpGet("{token}")]
	public async Task<IActionResult> Redirect(
		[FromRoute] string token,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return BadRequest("Invalid token.");
		}

		string? longUrl = await _service.GetLongUrlByTokenAsync(token, cancellationToken);

		if (longUrl is null)
		{
			return NotFound(token);
		}

		return Redirect(longUrl);
	}

	[AllowAnonymous]
	[HttpGet("urls")]
	public async Task<IActionResult> GetUrls(
		[FromQuery] int page,
		[FromQuery] int pageSize,
		CancellationToken cancellationToken)
	{
		Pagination pagination = new()
		{
			Page = page,
			PageSize = pageSize
		};

		ValidationResult? validationResult = await _paginationValidator.ValidateAsync(pagination, cancellationToken);

		if (validationResult.IsValid is false)
		{
			return BadRequest(validationResult.Errors);
		}

		PagedResult<ShortenUrl> result = await _service.GetAllAsync(pagination, cancellationToken);

		string baseUrl = $"{Request.Scheme}://{Request.Host}";

		return Ok(new PagedResult<ShortenUrlDetails>
		{
			Items = result.Items.Select(s => ShortenUrlDetails.FromShortenUrl(s, baseUrl)).ToList(),
			TotalCount = result.TotalCount
		});
	}

	[Authorize(Policy = nameof(PermissionType.UrlViewDetails))]
	[HttpGet("urls/{id:long}")]
	public async Task<IActionResult> GetById(
		[FromRoute] long id,
		CancellationToken cancellationToken)
	{
		ShortenUrl? shortenUrl = await _service.GetByIdAsync(id, cancellationToken);

		if (shortenUrl is null)
		{
			return NotFound("Shorten URL with such id not found.");
		}

		string baseUrl = $"{Request.Scheme}://{Request.Host}";
		ShortenUrlDetails details = ShortenUrlDetails.FromShortenUrl(shortenUrl, baseUrl);

		return Ok(details);
	}

	[Authorize(Policy = nameof(PermissionType.UrlDelete))]
	[HttpDelete("urls/{id:long}")]
	public async Task<IActionResult> Delete(
		[FromRoute] int id,
		CancellationToken cancellationToken)
	{
		string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

		if (string.IsNullOrWhiteSpace(userId) || int.TryParse(userId, out int parsedUserId) is false)
		{
			return Unauthorized();
		}

		ShortenUrl? shortenUrl = await _service.GetByIdAsync(id, cancellationToken);

		if (shortenUrl is null)
		{
			return NotFound("Shorten URL with such id not found.");
		}

		bool canDeleteAny = User.HasClaim("permission", nameof(PermissionType.UrlDelete));
		bool isOwner = shortenUrl.CreatedById == parsedUserId;

		if (canDeleteAny is false && isOwner is false)
		{
			return Forbid();
		}

		await _service.DeleteAsync(id, cancellationToken);

		return Ok();
	}
}