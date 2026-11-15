using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.DTO.Outgoing.Person
{
    /// <summary>
    /// Краткие сведения о персоне
    /// </summary>
    public class PersonDTO(UserGuid userId, string fullname, string? avatarUrl) : IPersonDTO
    {
        /// <summary>
        /// Идентификатор
        /// </summary>
        public UserGuid Id { get; } = userId;

        /// <summary>
        /// Фамилия, имя, отчество
        /// </summary>
        public string Fullname { get; } = fullname;

        /// <summary>
        /// Ссылка на файл с фотографией
        /// </summary>
        public string? Photo { get; } = avatarUrl;
    }
}
