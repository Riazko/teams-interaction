using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Endpoints.Integrations.ExportProjectInstances.DTO
{
    public class ExportProjectInstancePersonDTO(UserGuid id, string fullname)
    {
        [JsonPropertyName("id")]
        public UserGuid Id { get; } = id;

        [JsonPropertyName("fullname")]
        public string Fullname { get; } = fullname;
    }
}
