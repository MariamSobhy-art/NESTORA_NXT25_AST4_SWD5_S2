using FluentValidation;
using Nestora.Application.Common;
using System.Text.Json;

namespace Nestora.API.Middleware;

public class ValidationFilter<T> : IEndpointFilter where T : class
{
    private readonly IValidator<T> _validator;

    public ValidationFilter(IValidator<T> validator)
    {
        _validator = validator;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var model = context.Arguments.OfType<T>().FirstOrDefault();
        if (model == null)
            return Results.BadRequest(ApiResponse<string>.Failure("Invalid request body."));

        var validationResult = await _validator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Results.BadRequest(ApiResponse<string>.Failure("Validation failed.", errors));
        }

        return await next(context);
    }
}
