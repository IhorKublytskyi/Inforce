using FluentValidation;
using Inforce.Storefront.Models.Auth;

namespace Inforce.Storefront.Validators.Auth;

public class RegisterValidator : AbstractValidator<RegisterRequest>
{
	public RegisterValidator()
	{
		RuleFor(r => r.Login)
			.NotEmpty()
			.WithMessage("Login is required.")
			.MinimumLength(3)
			.WithMessage("Login must be at least 3 characters long.");

		RuleFor(r => r.Email)
			.NotEmpty()
			.WithMessage("Email is required.")
			.EmailAddress()
			.WithMessage("Invalid email format.");

		RuleFor(r => r.Password)
			.NotEmpty()
			.WithMessage("Password is required.")
			.MinimumLength(6)
			.WithMessage("Password must be at least 6 characters long.");
	}
}