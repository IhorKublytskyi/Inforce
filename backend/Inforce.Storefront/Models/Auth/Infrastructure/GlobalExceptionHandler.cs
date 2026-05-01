using Inforce.Services.ShortenUrls.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Inforce.Storefront.Models.Infrastructure;

public class GlobalExceptionHandler(
	ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(
		HttpContext httpContext,
		Exception exception,
		CancellationToken cancellationToken)
	{
		logger.LogError(exception, "An unhandled exception has occurred: {Message}", exception.Message);

		var (status, title) = exception switch
		{
			NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
			DuplicateException => (StatusCodes.Status409Conflict, "Already Exist"),
			InvalidOperationException => (StatusCodes.Status400BadRequest, "Bad Request"),
			_ => (StatusCodes.Status500InternalServerError, "Server Error")
		};

		ProblemDetails problemDetails = new()
		{
			Status = status,
			Title = title,
			Detail = exception.Message
		};

		httpContext.Response.StatusCode = status;

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

		return true;
	}
}