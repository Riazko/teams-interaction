using TeamProject.Domain.ValueObjects;

namespace TeamProject.App.Customization
{
    public static class ValueObjectValidationExtensions
    {
        public static RouteHandlerBuilder AutomaticallyValidateValueObjects(this RouteHandlerBuilder builder)
        {
            builder.AddEndpointFilterFactory((routeHandlerContext, next) =>
            {
                var parameters = routeHandlerContext.MethodInfo.GetParameters();
                var activeFilters = new List<IEndpointFilter>();

                foreach (var parameter in parameters)
                {
                    // Ищем, реализует ли тип параметра интерфейс IValueObject<,>
                    var voInterface = parameter.ParameterType.GetInterfaces()
                        .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValueObject<,>));

                    if (voInterface != null)
                    {
                        var genericArguments = voInterface.GetGenericArguments();
                        var tSelf = parameter.ParameterType;
                        var tInner = genericArguments[0]; // Получаем TInner (int, string, Guid...)

                        // Динамически конструируем тип нашего Generic-фильтра
                        var filterType = typeof(ValueObjectValidationFilter<,>).MakeGenericType(tSelf, tInner);

                        // Создаем экземпляр фильтра с помощью контейнера зависимостей
                        var filterInstance = (IEndpointFilter)ActivatorUtilities.CreateInstance(
                            routeHandlerContext.ApplicationServices,
                            filterType
                        );

                        activeFilters.Add(filterInstance);
                    }
                }

                // Если для этого эндпоинта фильтры не нужны, просто идем дальше
                if (activeFilters.Count == 0)
                {
                    return next;
                }

                // Возвращаем цепочку выполнения: последовательно вызываем каждый созданный фильтр
                return async (context) =>
                {
                    EndpointFilterDelegate currentNext = next;

                    // Оборачиваем фильтры с конца в начало, чтобы они выполнялись в правильном порядке
                    for (int i = activeFilters.Count - 1; i >= 0; i--)
                    {
                        var filter = activeFilters[i];
                        var localNext = currentNext;
                        currentNext = (invocationContext) => filter.InvokeAsync(invocationContext, localNext);
                    }

                    return await currentNext(context);
                };
            });

            return builder;
        }
    }
}
