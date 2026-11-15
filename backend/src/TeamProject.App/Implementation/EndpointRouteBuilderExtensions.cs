using TeamProject.Shared;

namespace TeamProject.App.Implementation
{
    public static class EndpointRouteBuilderExtensions
    {
        public static IEndpointRouteBuilder MapModuleEndpoints(this IEndpointRouteBuilder builder)
        {
            // Область видимости (Scope) гарантирует корректное разрешение зависимостей, если они нужны
            using var scope = builder.ServiceProvider.CreateScope();

            // Извлекаем абсолютно все эндпоинты, которые модули зарегистрировали в DI
            var endpoints = scope.ServiceProvider.GetServices<IEndpoint>();

            foreach (var endpoint in endpoints)
            {
                endpoint.Register(builder);
            }

            // TODO: изменить интерфейс endpoint.Register чтобы он возвращал RouteHandlerBuilder
            // builder.AutomaticallyValidateValueObjects();

            return builder;
        }
    }
}
