namespace TeamProject.Presentation.WebApi.DTO.Incoming
{
    /// <summary>
    /// Загружаемый на сервер файл с телом, сериализованным алгоритмом Base64
    /// </summary>
    /// <param name="Name">Имя файла (с расширением)</param>
    /// <param name="Base64">Сериализованное тело файла</param>
    internal record Base64SerializedFileDTO(string? Name, string? Base64);
}
