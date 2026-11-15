using TeamProject.Domain.ValueObjects.ProjectInstance;

namespace TeamProject.Catalog.Contract.Models
{
    public record UserProjectRole(InstanceId InstanceId, string Title, InstanceNumber InstanceNumber, string Role);
}
