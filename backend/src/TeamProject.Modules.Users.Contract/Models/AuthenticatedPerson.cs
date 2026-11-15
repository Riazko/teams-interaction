namespace TeamProject.Modules.Users.Contract.Models
{
    public record AuthenticatedPerson(IPerson Person, IPerson? OriginalPerson);
}
