using FluentValidation;
using FluentValidation.Results;
using Inforce.DataProvider.Entities;
using Inforce.Services;
using Inforce.Services.Tokens.Models;
using Inforce.Services.Users.Abstractions;
using Inforce.Storefront.Models.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Inforce.Storefront.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
	private readonly IValidator<RegisterRequest> _registerValidator;
	private readonly IValidator<LoginRequest> _loginValidator;
	private readonly ITokenService _refreshTokenService;
	private readonly IUserService _userService;
	private readonly IPasswordHasher _passwordHasher;
	private readonly IJwtTokenProvider _jwtTokenProvider;

	public AuthController(
		IValidator<RegisterRequest> registerValidator,
		IPasswordHasher passwordHasher,
		IUserService userService,
		IValidator<LoginRequest> loginValidator,
		IJwtTokenProvider jwtTokenProvider,
		ITokenService refreshTokenService)
	{
		_registerValidator = registerValidator;
		_passwordHasher = passwordHasher;
		_userService = userService;
		_loginValidator = loginValidator;
		_jwtTokenProvider = jwtTokenProvider;
		_refreshTokenService = refreshTokenService;
	}

	[HttpPost("register")]
	public async Task<IActionResult> Register(
		[FromBody] RegisterRequest request,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		ValidationResult? validationResult = await _registerValidator.ValidateAsync(request, cancellationToken);

		if (validationResult.IsValid is false)
		{
			foreach (var error in validationResult.Errors)
			{
				ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
			}
			return ValidationProblem(ModelState);
		}

		User existingUserByLogin = await _userService.GetByLoginAsync(request.Login, cancellationToken);

		if (existingUserByLogin is not null)
		{
			return BadRequest($"User with login '{request.Login}' already exists.");
		}

		User existingUserByEmail = await _userService.GetByEmailAsync(request.Email, cancellationToken);

		if (existingUserByEmail is not null)
		{
			return BadRequest($"User with email '{request.Email}' already exists.");
		}

		User user = new()
		{
			Login = request.Login,
			Email = request.Email,
			PasswordHash = _passwordHasher.HashPassword(request.Password),
			CreatedAt = DateTime.UtcNow
		};

		await _userService.CreateAsync(user, cancellationToken);

		return Ok("You have successfully registered.");
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login(
		[FromBody] LoginRequest request,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		ValidationResult? validationResult = await _loginValidator.ValidateAsync(request, cancellationToken);

		if (validationResult.IsValid is false)
		{
			foreach (var error in validationResult.Errors)
			{
				ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
			}
			return ValidationProblem(ModelState);
		}

		User? user = await _userService.GetByEmailAsync(request.Email, cancellationToken);

		if (user is null)
		{
			return BadRequest("User with this email doesn't exist.");
		}

		bool isPasswordValid = _passwordHasher.VerifyHashedPassword(user.PasswordHash, request.Password);

		if (isPasswordValid is false)
		{
			return BadRequest("Invalid email or password.");
		}

		string accessToken = _jwtTokenProvider.GenerateJwtToken(user);
		RefreshToken refreshToken = await _refreshTokenService.GenerateRefreshTokenAsync(user, cancellationToken);
		
		Response.Cookies.Append("token", accessToken);

		return Ok(new TokensModel(accessToken, refreshToken.Body));
	}

	[HttpPost("refresh")]
	public async Task<IActionResult> Refresh(
		[FromBody] RefreshRequest request,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(request.RefreshToken))
		{
			return BadRequest("Refresh token is required.");
		}

		RefreshToken? refreshToken = await _refreshTokenService.GetByBodyAsync(request.RefreshToken, cancellationToken);

		if (refreshToken is null)
		{
			return BadRequest("Invalid refresh token.");
		}

		TokensModel tokens = await _refreshTokenService.RotateTokenAsync(request.RefreshToken, cancellationToken);

		return Ok(tokens);
	}
}