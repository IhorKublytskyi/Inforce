using FluentValidation;
using Inforce.Storefront.Models.Auth;

namespace Inforce.Storefront.Validators.Auth;

public class LoginValidator : AbstractValidator<LoginRequest>
{
	public LoginValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("Email is required.")
			.EmailAddress().WithMessage("A valid email address is required.")
			.MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage("Password is required.");
	}
}