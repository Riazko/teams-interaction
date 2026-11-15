using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.LowLevel.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;

namespace TeamProject.Presentation.WebApi.Endpoints.User
{
    internal class GetUserProfileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapGet("/api/v2/user", HandleAsync)
                .RequireAuthorization()
                .WithTags("user")
                .Produces(StatusCodes.Status200OK, typeof(GetUserProfileResponseDTO))
                .Produces(StatusCodes.Status403Forbidden);
        }

        private record RolesDTO
        {
            public bool IsAdmin { get; init; }
            public bool IsAuditor { get; init; }
            public bool IsCurator { get; init; }
            public bool IsExternal { get; init; }
            public bool IsStudent { get; init; }
            public bool IsExpert { get; init; }
            public bool IsProgramHead { get; init; }
            public bool IsCustomer { get; init; }
        }

        private record FlagsDTO
        {
            public bool IsVideoInstructionsShown { get; init; }
            public bool IsInvitationToTelegramBotShown { get; init; }
        }

        private record PersonDTO(string Fullname, Uri? Photo);
        private record ContactsDTO(EmailAddress? Email, PhoneNumber? Phone);
        private record GetUserProfileResponseDTO(UserGuid Id, PersonDTO Person, ContactsDTO Contacts, RolesDTO Roles, FlagsDTO Flags);

        private static async Task<IResult> HandleAsync(
            IAuthenticatedUser user,
            IUsersModule usersModule,
            ILowLevelModuleAPI lowLevelModule,
            CancellationToken cancellationToken)
        {
            var person = usersModule.GetPerson(user.Guid);

            var personDetails = await person.GetDetailsAsync(cancellationToken);

            var personDto = new PersonDTO(personDetails.FullName, personDetails.AvatarUrl);
            var contactsDto = new ContactsDTO(personDetails.EmailAddress, personDetails.PhoneNumber);

            // TODO: пока отключено, все равно не используют
            var flagsDto = new FlagsDTO()
            {
                IsVideoInstructionsShown = true,
                IsInvitationToTelegramBotShown = true,
            };

            var roles = new RolesDTO()
            {
                IsAdmin = user.IsAdmin,
                IsAuditor = user.IsReader,
                IsProgramHead = await lowLevelModule.IsUserAProgramHead(user.Guid, cancellationToken),
                IsExternal = personDetails.IsExternal,
                IsCurator = await lowLevelModule.IsUserAnInternalCurator(user.Guid, cancellationToken) || await lowLevelModule.IsUserAnExternalCurator(user.Guid, cancellationToken),
                IsStudent = await lowLevelModule.IsUserAStudent(user.Guid, cancellationToken),
                IsExpert = await lowLevelModule.IsUserAnExpert(user.Guid, cancellationToken),
                IsCustomer = await lowLevelModule.IsUserACustomer(user.Guid, cancellationToken),
            };

            return Results.Ok(new GetUserProfileResponseDTO(user.Guid, personDto, contactsDto, roles, flagsDto));
        }
    }
}
