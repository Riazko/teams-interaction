using Microsoft.Extensions.DependencyInjection;
using TeamProject.Presentation.Consumer.Implementation;
using TeamProject.Presentation.Consumer.Subscriptions;

namespace TeamProject.Presentation.Consumer
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceBusConsumer(this IServiceCollection services)
        {
            services.AddSingleton<ServiceBusActiveClient>();
            services.AddHostedService<ServiceBusConsumer>();

            services.AddScoped<IServiceBusConsumerSubscription, CreateCompanySubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, UpdateCompanySubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, PublishProjectPassportSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, ChangeProjectPassportSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, DeleteExpertSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, UpdateUserSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, CreatePublicationResponseSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, CreateProjectReviewSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, UpdateProjectReviewSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, UpdateTeamSubscription>();
            services.AddScoped<IServiceBusConsumerSubscription, DeleteTeamSubscription>();

            return services;
        }
    }
}
