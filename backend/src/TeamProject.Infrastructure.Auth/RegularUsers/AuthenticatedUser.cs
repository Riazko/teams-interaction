using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.Infrastructure.Auth.RegularUsers
{
    internal class AuthenticatedUser(IHttpContextAccessor httpContextAccessor) : IAuthenticatedUser, IAuthenticatedUserInitializer
    {
        /// <summary>
        /// Имя клэйма зависит от настроек keycloak
        /// </summary>
        private const string CLAIM_TYPE_USER = "user";

        private UserInternal? user = null;
        private IAuthenticatedOriginalUser? originalUser = null;

        public UserGuid Guid => user?.Guid ?? throw new NullReferenceException();

        public bool IsReader => user?.IsReader ?? false;

        public bool IsAdmin => user?.IsAdmin ?? false;

        public UserPermissions Permissions => user?.Permissions ?? UserPermissions.None;

        public IAuthenticatedOriginalUser GetOriginalUser() => originalUser ?? throw new NullReferenceException();

        public async Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
        {
            var httpContext = httpContextAccessor.HttpContext;

            if (httpContext is null)
            {
                return false;
            }

            var accountGuid = GetAccountGuid(httpContext);

            if (accountGuid is null)
            {
                return false;
            }

            var usersModule = httpContext.RequestServices.GetRequiredService<IUsersModule>();

            var authenticationResult = await usersModule.AuthenticateRegularUserAsync(accountGuid.Value, cancellationToken);

            if (authenticationResult is null)
            {
                return false;
            }

            await ProcessAuthenticationResultAsync(authenticationResult, cancellationToken);

            return true;
        }

        private async Task ProcessAuthenticationResultAsync(AuthenticatedPerson authenticatedPerson, CancellationToken cancellationToken = default)
        {
            var person = authenticatedPerson.Person;
            var personDetails = await person.GetDetailsAsync(cancellationToken);

            user = new UserInternal(personDetails);

            originalUser = user;

            if (authenticatedPerson.OriginalPerson is not null)
            {
                var originalPerson = authenticatedPerson.OriginalPerson;

                originalUser = new UserInternal(await originalPerson.GetDetailsAsync(cancellationToken));
            }
        }

        private static Guid? GetAccountGuid(HttpContext httpContext)
        {
            var userClaim = httpContext.User.Claims.SingleOrDefault(claim => claim.Type == CLAIM_TYPE_USER);

            if (userClaim is null)
            {
                return null;
            }

            var token = userClaim.Value;

            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(token);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                if (document.RootElement.TryGetProperty("person", out var personJsonElement))
                {
                    if (personJsonElement.TryGetProperty("guid", out var guidJsonElement))
                    {
                        if (guidJsonElement.TryGetGuid(out var guid))
                        {
                            return guid;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                return null;
            }
            return null;
        }

        private record UserInternal : IAuthenticatedOriginalUser
        {
            public UserInternal(IPersonDetails person)
            {
                Guid = person.Guid;

                var isAdmin = person.Permissions.HasFlag(UserPermissions.Writer);
                var isReader = person.Permissions.HasFlag(UserPermissions.Reader);

                IsAdmin = isAdmin;
                IsReader = isReader || isAdmin;

                Permissions = person.Permissions;
            }

            public UserGuid Guid { get; }
            public bool IsAdmin { get; }
            public bool IsReader { get; }
            public UserPermissions Permissions { get; }
        }
    }
}
