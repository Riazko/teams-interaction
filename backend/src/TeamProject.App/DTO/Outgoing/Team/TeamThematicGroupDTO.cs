namespace TeamProject.App.DTO.Outgoing.Team
{
    /// <summary>
    /// Состав участников тематической группы
    /// </summary>
    /// <param name="IsMain">Признак того, что тематическая группа по основной образовательной программе проекта</param>
    /// <param name="Program">Образовательная программа</param>
    /// <param name="Curator">Куратор тематической группы</param>
    /// <param name="Students">Студенты</param>
    /// <param name="CompetencyBasedRoles">Компетентностные роли</param>
    /// <param name="Permissions">Разрешения для текущего пользователя</param>
    public record TeamThematicGroupDTO(
        bool IsMain,
        TeamProgramDTO Program,
        TeamCuratorDTO? Curator,
        IEnumerable<TeamStudentDTO> Students,
        IEnumerable<string> CompetencyBasedRoles,
        TeamPermissionsDTO Permissions);
}
