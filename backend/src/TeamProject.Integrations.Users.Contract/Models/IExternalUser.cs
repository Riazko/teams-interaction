namespace TeamProject.Integrations.Users.Contract.Models
{
    public interface IExternalUser
    {
        public string Username { get; }
        public Guid PersonId { get; }
        public string? PersonLastName { get; }
        public string? PersonFirstName { get; }
        public string? PersonMiddleName { get; }
        public string PersonName { get; }
        public string? EmailAddress { get; }
        public bool IsExternal { get; }
    }
}
