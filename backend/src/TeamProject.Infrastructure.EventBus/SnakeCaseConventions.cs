using CaseConverter;
using EasyNetQ;

namespace TeamProject.Infrastructure.EventBus
{
    internal class SnakeCaseConventions : Conventions
    {
        public SnakeCaseConventions(ITypeNameSerializer typeNameSerializer) : base(typeNameSerializer)
        {
            ExchangeNamingConvention = eventType => eventType.Name.ToSnakeCase();

            QueueNamingConvention = (eventType, subscriptionId) => subscriptionId.ToSnakeCase();
        }
    }
}
