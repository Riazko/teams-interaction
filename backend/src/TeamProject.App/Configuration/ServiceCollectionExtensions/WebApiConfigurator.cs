using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.OpenApi;
using TeamProject.App.Configuration.Presets;
using TeamProject.App.Customization;
using TeamProject.App.JsonConverters.DateAndTime;

namespace TeamProject.App.Configuration.ServiceCollectionExtensions
{
    internal static class WebApiConfigurator
    {
        public static IServiceCollection ConfigureAppWebApi(this IServiceCollection services)
        {
            services.AddCors(cors =>
            {
                cors.AddPolicy(CorsPolicies.AllowAny.Name, CorsPolicies.AllowAny.Policy);
            });

            services.AddControllers(options =>
            {
                options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
            })
            .AddJsonOptions(jsonOptions =>
            {
                // встроенные типы данных
                jsonOptions.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
                jsonOptions.JsonSerializerOptions.Converters.Add(new DateOnlyNullableJsonConverter());
                jsonOptions.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
                jsonOptions.JsonSerializerOptions.Converters.Add(new TimeOnlyNullableJsonConverter());
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                //// Отключаем стандартное поведение контроллеров с аттрибутом [ApiController]
                //// Информация взята здесь: https://learn.microsoft.com/ru-ru/aspnet/core/web-api/

                // отключить какое-то там поведение для работа с файлами
                options.SuppressConsumesConstraintForFormFileParameters = true;

                // отключить вывод источника привязки
                options.SuppressInferBindingSourcesForParameters = true;

                //// отключить автоматическую активацию отклика HTTP 400
                //options.SuppressModelStateInvalidFilter = true;

                // отключить автоматическое создание ProblemDetails для кодов состояния ошибок
                options.SuppressMapClientErrors = true;

                options.InvalidModelStateResponseFactory = context => ValidationFailedResponseFactory.Get(context);
            })
            .AddMvcOptions(options =>
            {
                options.MaxModelValidationErrors = 50;
                options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Обязательное поле");
            });

            //builder.Services.ConfigureHttpJsonOptions(options =>
            //{
            //    // Подключаем валидатор Vogen свойств
            //    options.SerializerOptions.TypeInfoResolver = VogenUnifiedValidationResolver.Create();
            //});

            services.AddRouting(routing =>
            {
                routing.AppendTrailingSlash = true;
                routing.LowercaseUrls = true;
                routing.LowercaseQueryStrings = true;
            });

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.ToString());
                options.SchemaFilter<ValueObjectSchemaFilter>();
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"Введите JWT токен авторизации.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
            });

            return services;
        }
    }
}
