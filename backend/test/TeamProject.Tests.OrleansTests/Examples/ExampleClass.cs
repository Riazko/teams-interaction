using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Tests.OrleansTests.Examples
{
    [GenerateSerializer]
    internal class ExampleClass
    {
        [Id(0)]
        public ProjectId ProjectId { get; set; } = null!;

        [Id(1)]
        public UserGuid UserGuid { get; set; } = null!;

        [Id(2)]
        public EmailAddress PrimaryEmail { get; set; } = null!;

        [Id(3)]
        public EmailAddress? SecondaryEmail { get; set; }
    }
}
