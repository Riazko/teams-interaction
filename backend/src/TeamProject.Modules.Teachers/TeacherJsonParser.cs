using System.Text.Json;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Teachers.Contract.Models;

namespace TeamProject.Modules.Teachers
{
    internal static class TeacherJsonParser
    {
        public static async Task<Teacher> Parse(Stream stream)
        {
            using JsonDocument document = await JsonDocument.ParseAsync(stream);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Ожидался JSON-объект");
            }

            TeacherKey? teacherId = null;
            string? lastName = null;
            string? firstName = null;
            string? middleName = null;
            DateOnly? birthDate = null;
            UserGuid? userGuid = null;
            string? adUserPrincipalName = null;

            if (document.RootElement.TryGetProperty("tkey", out var tkeyJsonElement))
            {
                var tkeyJsonElementValue = tkeyJsonElement.GetString();

                if (!string.IsNullOrWhiteSpace(tkeyJsonElementValue))
                {
                    teacherId = new TeacherKey(tkeyJsonElementValue);
                }
            }

            if (document.RootElement.TryGetProperty("lastName", out var lastNameJsonElement))
            {
                lastName = lastNameJsonElement.GetString() ?? string.Empty;
            }

            if (document.RootElement.TryGetProperty("firstName", out var firstNameJsonElement))
            {
                firstName = firstNameJsonElement.GetString() ?? string.Empty;
            }

            if (document.RootElement.TryGetProperty("middleName", out var middleNameJsonElement))
            {
                middleName = middleNameJsonElement.GetString() ?? string.Empty;
            }

            if (document.RootElement.TryGetProperty("birthDay", out var birthDayJsonElement))
            {
                if (DateOnly.TryParseExact(birthDayJsonElement.GetString(), "yyyy-MM-dd", out var birthDayJsonElementValue))
                {
                    birthDate = birthDayJsonElementValue;
                }
            }

            if (document.RootElement.TryGetProperty("adGuid", out var adGuidJsonElement))
            {
                if (adGuidJsonElement.TryGetGuid(out var guid))
                {
                    userGuid = new UserGuid(guid);
                }
            }

            if (document.RootElement.TryGetProperty("adLogin", out var adUserPrincipalNameJsonElement))
            {
                adUserPrincipalName = adUserPrincipalNameJsonElement.GetString();
            }

            if (teacherId is null || lastName is null || firstName is null || birthDate is null)
            {
                throw new ApplicationException("Неполные данные о преподавателе");
            }

            return new Teacher()
            {
                Id = teacherId,
                LastName = lastName,
                FirstName = firstName,
                MiddleName = middleName,
                BirthDate = birthDate.Value,
                UserId = userGuid,
                UserPrincipalName = adUserPrincipalName,
            };
        }
    }
}