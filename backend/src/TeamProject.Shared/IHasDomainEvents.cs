using System.Collections.ObjectModel;

namespace TeamProject.Shared
{
    public interface IHasDomainEvents
    {
        public ReadOnlyCollection<IDomainEvent> GetDomainEvents();

        public void ClearDomainEvents();
    }
}
