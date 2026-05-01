using FluentValidation;
using Inforce.Storefront.Models.ShortenUrls;

namespace Inforce.Storefront.Validators.ShortenUrls;

public class ShortenUrlValidator : AbstractValidator<ShortenUrlRequest>
{
	public ShortenUrlValidator()
	{
		RuleFor(x => x.Url)
			.NotEmpty().WithMessage("URL is required.")
			.Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
			.WithMessage("A valid absolute URL is required (e.g., https://google.com).");
	}
}