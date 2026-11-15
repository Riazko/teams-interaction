using TeamProject.Domain.ValueObjects;

namespace TeamProject.App.Customization
{
    public class ValueObjectValidationFilter<TSelf, TInner> : IEndpointFilter
        where TSelf : IValueObject<TSelf, TInner>
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            foreach (var argument in context.Arguments)
            {
                if (argument is TSelf valueObject)
                {
                    if (!TSelf.Validate(valueObject.Value, out var errorMessage))
                    {
                        return Results.Problem(
                            detail: errorMessage ?? "Невалидный параметр запроса.",
                            statusCode: StatusCodes.Status400BadRequest,
                            title: "Ошибка валидации параметра"
                        );
                    }
                }
            }

            return await next(context);
        }
    }
}
