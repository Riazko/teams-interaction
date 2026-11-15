using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Shared;
using static TeamProject.Showcase.Contract.Events.ShowcaseSiteVisibilityChanged;

namespace TeamProject.Showcase.Contract.Events
{
    /// <summary>
    /// Изменилась видимость сайта-визитки на заданной витрине лучших проектов
    /// </summary>
    /// <param name="ProjectInstanceId">Идентификатор экземпляра проекта (нужен для формирования гиперссылки)</param>
    /// <param name="ShowcaseType">Тип витрины проектов</param>
    /// <param name="Published">Опубликована или нет визитка проекта на заданной витрине</param>
    public record ShowcaseSiteVisibilityChanged(InstanceId ProjectInstanceId, AvailableShowcaseType ShowcaseType, bool Published) : IDomainEvent
    {
        public enum AvailableShowcaseType
        {
            Portal = 1,
            EduProgramSites = 2,
        };
    }
}
