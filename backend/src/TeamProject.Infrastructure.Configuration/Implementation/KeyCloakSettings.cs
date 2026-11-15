using TeamProject.Infrastructure.Auth;

namespace TeamProject.Infrastructure.Configuration.Implementation
{
    internal class KeyCloakSettings : IKeyCloakSettings
    {
        public string Issuer { get; set; } = null!;

        public string UserClaimName => "user";
    }
}
