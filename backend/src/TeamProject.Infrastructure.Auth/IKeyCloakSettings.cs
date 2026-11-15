namespace TeamProject.Infrastructure.Auth
{
    public interface IKeyCloakSettings
    {
        string Issuer { get; }

        string UserClaimName { get; }
    }
}
