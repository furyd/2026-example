using Example.Api.Models;
using Example.Api.Validators;

namespace Example.Api.Filters;

internal class ScrollingValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = (ScrollParameters?)context.Arguments.FirstOrDefault(argument => argument is ScrollParameters);

        if (request is null)
        {
            return await next(context);
        }

        var validator = context.HttpContext.RequestServices.GetRequiredService<ScrollParametersValidator>();

        var result = await validator.ValidateAsync(request);

        if (result.IsValid)
        {
            return await next(context);
        }

        return Results.ValidationProblem(result.ToDictionary());
    }
}