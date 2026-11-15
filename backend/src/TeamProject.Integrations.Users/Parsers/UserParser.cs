using System.Text.Json;
using TeamProject.Integrations.Users.Models;

namespace TeamProject.Integrations.Users.Parsers
{
    internal static class UserParser
    {
        public static ExternalUser? Parse(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.TryGetProperty("person", out var personJsonElement))
            {
                string? personId = null;

                if (personJsonElement.TryGetProperty("id", out var personIdJsonElement))
                {
                    personId = personIdJsonElement.GetString();
                }

                if (string.IsNullOrEmpty(personId))
                {
                    return null;
                }

                Guid? personGuid = null;

                if (personJsonElement.TryGetProperty("guid", out var personGuidJsonElement))
                {
                    if (personGuidJsonElement.TryGetGuid(out var personGuidValue))
                    {
                        personGuid = personGuidValue;
                    }
                }

                if (!personGuid.HasValue || personGuid.Equals(Guid.Empty))
                {
                    return null;
                }

                var lastName = personJsonElement
                    .GetProperty("lastName")
                    .GetString();

                var firstName = personJsonElement
                    .GetProperty("firstName")
                    .GetString();

                var middleName = personJsonElement
                    .GetProperty("middleName")
                    .GetString();

                var personName = BuildFullName(lastName, firstName, middleName);

                if (string.IsNullOrWhiteSpace(personName))
                {
                    return null;
                }

                var emailAddress = personJsonElement
                    .GetProperty("email")
                    .GetString();

                bool isExternal = false;

                if (document.RootElement.TryGetProperty("roles", out var rolesJsonElement) && (rolesJsonElement.ValueKind == JsonValueKind.Array))
                {
                    foreach (var roleJsonElement in rolesJsonElement.EnumerateArray())
                    {
                        if (roleJsonElement.TryGetProperty("userType", out var userTypeJsonElement) && (userTypeJsonElement.ValueKind == JsonValueKind.String))
                        {
                            if (userTypeJsonElement.GetString() == "External")
                            {
                                isExternal = true;
                            }
                        }
                    }
                }

                return new ExternalUser(personId, personGuid.Value, lastName?.Trim(), firstName?.Trim(), middleName?.Trim(), personName, emailAddress, isExternal);
            }

            return null;
        }

        private static string BuildFullName(string? lastName, string? firstName, string? middleName)
        {
            List<string> nameParts = [];

            if (!string.IsNullOrEmpty(lastName))
            {
                nameParts.Add(lastName);
            }

            if (!string.IsNullOrEmpty(firstName))
            {
                nameParts.Add(firstName);
            }

            if (!string.IsNullOrEmpty(middleName))
            {
                nameParts.Add(middleName);
            }

            return string.Join(' ', nameParts).Trim();
        }
    }
}
