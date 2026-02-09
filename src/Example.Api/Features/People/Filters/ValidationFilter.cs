using Example.Api.Features.People.Models.Requests;
using Example.Api.Features.People.Validators;

namespace Example.Api.Features.People.Filters;

internal class ValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = (PersonRequest?)context.Arguments.FirstOrDefault(argument => argument is PersonRequest);

        if (request is null)
        {
            return await next(context);
        }

        var validator = context.HttpContext.RequestServices.GetRequiredService<PersonRequestValidator>();

        var result = await validator.ValidateAsync(request);

        if (result.IsValid)
        {
            return await next(context);
        }

        return Results.ValidationProblem(result.ToDictionary());
    }
}