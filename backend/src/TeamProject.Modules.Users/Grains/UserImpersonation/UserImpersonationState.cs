namespace TeamProject.Modules.Users.Grains.UserImpersonation
{
    [GenerateSerializer]
    internal class UserImpersonationState
    {
        [Id(0)]
        public Dictionary<Guid, Guid> Impersonations { get; set; } = null!;
    }
}
