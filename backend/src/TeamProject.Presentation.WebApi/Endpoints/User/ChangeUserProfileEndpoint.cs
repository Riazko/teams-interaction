using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Users.Contract;
using TeamProject.Presentation.WebApi.DTO.Incoming;
using TeamProject.Shared;
using TeamProject.Shared.EventBus;

namespace TeamProject.Presentation.WebApi.Endpoints.User
{
    internal class ChangeUserProfileEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/user", HandleAsync)
                .RequireAuthorization()
                .WithTags("user")
                .Produces(StatusCodes.Status200OK, typeof(ChangeUserProfileResponseDTO));
        }

        private class ChangeUserProfileRequestDTO
        {
            public EmailAddress? Email { get; set; }
            public PhoneNumber? Phone { get; set; }
            public Base64SerializedFileDTO? Photo { get; set; }
            public bool? DeletePhoto { get; set; }
        }

        private record PersonDTO(string Fullname, Uri? Photo);
        private record ContactsDTO(EmailAddress? Email, PhoneNumber? Phone);
        private record ChangeUserProfileResponseDTO(UserGuid Id, PersonDTO Person, ContactsDTO Contacts);

        private static async Task<IResult> HandleAsync(
            [FromBody] ChangeUserProfileRequestDTO requestDTO,
            IEventBus eventBus,
            IAuthenticatedUser user,
            IUsersModule usersModule,
            CancellationToken cancellationToken)
        {
            var person = usersModule.GetPerson(user.Guid);

            if (!await person.ExistsAsync(cancellationToken))
            {
                return Results.Forbid();
            }

            await person.SetContactsAsync(requestDTO.Email, requestDTO.Phone, cancellationToken);

            if (requestDTO.Photo is not null && requestDTO.Photo.Name is not null && requestDTO.Photo.Base64 is not null && UploadedFile.TryCreateFromBase64String(requestDTO.Photo.Name, requestDTO.Photo.Base64, out var avatar))
            {
                await person.UploadAvatarAsync(avatar.Name, avatar.Content, cancellationToken);
            }
            else if (requestDTO.DeletePhoto ?? false)
            {
                await person.DeleteAvatarAsync(cancellationToken);
            }

            var personDetails = await person.GetDetailsAsync(cancellationToken);

            var personDto = new PersonDTO(personDetails.FullName, personDetails.AvatarUrl);

            var contactsDto = new ContactsDTO(personDetails.EmailAddress, personDetails.PhoneNumber);

            return Results.Ok(new ChangeUserProfileResponseDTO(personDetails.Guid, personDto, contactsDto));
        }
    }
}