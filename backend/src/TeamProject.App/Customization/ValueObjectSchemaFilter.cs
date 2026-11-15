using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using TeamProject.Domain.ValueObjects;

namespace TeamProject.App.Customization
{
    public class ValueObjectSchemaFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema is not OpenApiSchema openApiSchema)
            {
                return;
            }

            // Проверяем, реализует ли тип наш интерфейс IValueObject<,>
            var valueObjectInterface = context.Type
                .GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValueObject<,>));

            if (valueObjectInterface is not null)
            {
                // Вытаскиваем тип внутреннего примитива (например, int или Guid)
                var innerType = valueObjectInterface.GetGenericArguments()[1];

                openApiSchema.Properties?.Clear();

                // Маппим тип Swagger на примитивный тип .NET
                if (innerType == typeof(int))
                {
                    openApiSchema.Type = JsonSchemaType.Integer;
                    openApiSchema.Format = "int32";
                }
                else if (innerType == typeof(long))
                {
                    openApiSchema.Type = JsonSchemaType.Integer;
                    openApiSchema.Format = "int64";
                }
                else if (innerType == typeof(bool))
                {
                    openApiSchema.Type = JsonSchemaType.Boolean;
                }
                else if (innerType == typeof(string))
                {
                    openApiSchema.Type = JsonSchemaType.String;
                }
                else if (innerType == typeof(Guid))
                {
                    openApiSchema.Type = JsonSchemaType.String;
                    openApiSchema.Format = "uuid";
                }
            }
        }
    }
}
