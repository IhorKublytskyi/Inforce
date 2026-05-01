using FluentValidation;
using Inforce.DataProvider.Entities;

namespace Inforce.Storefront.Validators.ShortenUrls;

public class PaginationValidator : AbstractValidator<Pagination>
{
	public PaginationValidator()
	{
		RuleFor(x => x.Page)
			.GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1.");

		RuleFor(x => x.PageSize)
			.InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
	}
}