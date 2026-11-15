using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstancePublishedDTO(DateTime publishedAt, ExportProjectInstancePublishedDTO.PublisherDTO publisher, string comment)
    {
        [JsonPropertyName("date")]
        public DateTime PublishedAt { get; set; } = publishedAt;

        [JsonPropertyName("user")]
        public PublisherDTO Publisher { get; set; } = publisher;

        [JsonPropertyName("comment")]
        public string Comment { get; set; } = comment;

        [JsonPropertyName("documents")]
        public IEnumerable<ExportProjectInstanceDocumentDTO> Documents { get; set; } = [];

        /// <summary>
        /// Информация о пользователе, опубликовавшем результаты проекта/итерации
        /// </summary>
        public class PublisherDTO(UserGuid id, string fullname, string role)
        {
            public UserGuid Id { get; } = id;

            public string Fullname { get; } = fullname;

            public string Role { get; } = role;
        }
    }
}
