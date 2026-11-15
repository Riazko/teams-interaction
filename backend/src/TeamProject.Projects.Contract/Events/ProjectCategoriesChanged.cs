using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Shared;

namespace TeamProject.Projects.Contract.Events
{
    public record ProjectCategoriesChanged(ProjectId ProjectId, ProjectCategories Categories) : IDomainEvent;
}
