namespace TeamProject.App.DTO.Outgoing.Person
{
    public interface IPersonDTO
    {
        /// <summary>
        /// Фамилия, имя, отчество
        /// </summary>
        public string Fullname { get; }

        /// <summary>
        /// Ссылка на файл с фотографией
        /// </summary>
        public string? Photo { get; }
    }
}
