using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Shared.EventBus;

namespace TeamProject.Domain.Events
{
    public record SubgroupDeleteReceived(SubgroupId SubgroupId) : IEvent;
}
