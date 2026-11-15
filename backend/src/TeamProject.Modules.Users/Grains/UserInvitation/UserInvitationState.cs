namespace TeamProject.Modules.Users.Grains.UserInvitation
{
    [GenerateSerializer]
    internal class UserInvitationState
    {
        [Id(0)]
        public Guid UserGuid { get; set; }

        [Id(1)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
