using System.Collections.ObjectModel;

namespace TeamProject.Shared
{
    public abstract class Entity
    {
        private readonly List<IDomainEvent> _domainEvents = [];

        public ReadOnlyCollection<IDomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();

        public void ClearDomainEvents() => _domainEvents.Clear();

        protected void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
    }
}
