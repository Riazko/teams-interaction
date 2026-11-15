using System.Text.Json;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.EduPrograms.Contract.Models;

namespace TeamProject.Integrations.EduPrograms
{
    internal static class EduProgramParser
    {
        public static IEnumerable<ProgramId> ParseEduProgramIds(string json)
        {
            var programIds = new List<ProgramId>();

            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var jsonElement in document.RootElement.EnumerateArray())
                {
                    programIds.Add(new ProgramId(jsonElement.GetProperty("id").GetInt32()));
                }
            }

            return programIds;
        }

        public static IEduProgram ParseEduProgram(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);

            var id = document.RootElement
                .GetProperty("id")
                .GetInt32();

            var title = document.RootElement
                .GetProperty("name")
                .GetString();

            var code = document.RootElement
                .GetProperty("cypher")
                .GetString();

            var uuid = document.RootElement
                .GetProperty("uniId")
                .GetString();

            var head = document.RootElement
                .GetProperty("head");

            var managers = document.RootElement
                .GetProperty("managers");

            if (string.IsNullOrEmpty(code))
            {
                throw new EduProgramServiceException("Program code must be non-empty");
            }

            if (string.IsNullOrEmpty(title))
            {
                throw new EduProgramServiceException("Program title must be non-empty");
            }

            if (string.IsNullOrEmpty(uuid))
            {
                throw new EduProgramServiceException("Program UUID must be non-empty");
            }

            AccountName? ropUserName = null;

            if (head.ValueKind == JsonValueKind.Object)
            {
                var username = head.GetProperty("username").GetString();

                if (!string.IsNullOrEmpty(username))
                {
                    ropUserName = new AccountName(username);
                }
            }

            var ropDeputyUserNames = new List<AccountName>();

            if (managers.ValueKind == JsonValueKind.Array)
            {
                foreach (var managerJsonElement in managers.EnumerateArray())
                {
                    var managerUsername = managerJsonElement
                        .GetProperty("username")
                        .GetString();

                    var managerService = managerJsonElement
                        .GetProperty("service")
                        .GetString();

                    if ((managerService == "ProjEdu") && (!string.IsNullOrWhiteSpace(managerUsername)))
                    {
                        ropDeputyUserNames.Add(new AccountName(managerUsername));
                    }
                }
            }

            code = (20 < code.Length) ? code[..19] : code;

            return new EduProgram(new ProgramId(id), title, new ProgramCode(code), new ProgramUuid(uuid), ropUserName, ropDeputyUserNames);
        }
    }
}
