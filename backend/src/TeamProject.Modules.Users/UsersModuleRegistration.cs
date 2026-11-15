using Microsoft.Extensions.DependencyInjection;
using Orleans.Storage;
using TeamProject.Infrastructure.Orleans.Storage;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Data;
using TeamProject.Modules.Users.Grains.Person;
using TeamProject.Modules.Users.Grains.SystemUser;
using TeamProject.Modules.Users.Grains.UserImpersonation;
using TeamProject.Modules.Users.Grains.UserInvitation;
using TeamProject.Modules.Users.Storage;
using TeamProject.Modules.Users.Storage.StateStorages;

namespace TeamProject.Modules.Users
{
    public static class UsersModuleRegistration
    {
        public static ISiloBuilder AddUsersModuleStorage(this ISiloBuilder builder)
        {
            builder.Services.AddKeyedSingleton<IGrainStorage>(UsersGrainStorage.NAME, (sp, key) =>
            {
                return ActivatorUtilities.CreateInstance<UsersGrainStorage>(sp);
            });

            return builder;
        }

        public static IServiceCollection AddUsersModule(this IServiceCollection services)
        {
            services.AddDbContext<UsersDbContext>();

            services.AddSingleton<ITypedGrainStateStorage<SystemUserState>, SystemUserStateStorage>();
            services.AddSingleton<ITypedGrainStateStorage<PersonState>, PersonStateStorage>();
            services.AddSingleton<ITypedGrainStateStorage<UserInvitationState>, UserInvitationStateStorage>();
            services.AddSingleton<ITypedGrainStateStorage<UserImpersonationState>, UserImpersonationStateStorage>();

            services.AddSingleton<IUsersModule, UsersModule>();

            return services;
        }
    }
}
