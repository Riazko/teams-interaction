namespace TeamProject.App.DTO.Outgoing.Team
{
    public record TeamDTO(
        TeamCustomerDTO? Customer,
        IEnumerable<TeamThematicGroupDTO> ThematicGroups,
        IEnumerable<TeamExpertDTO> Experts,
        bool CanCreateGitLab,
        string? GitLabGroupUrl,
        bool CanInviteExperts,
        bool IsTeamLocked,
        bool CanUnlockTeam);
}
