using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.EduPrograms.Contract.Models;

namespace TeamProject.Integrations.EduPrograms
{
    internal class EduProgram(ProgramId id, string title, ProgramCode code, ProgramUuid uuid, AccountName? ropUsername, IEnumerable<AccountName> ropDeputyUsernames) : IEduProgram
    {
        public ProgramId Id { get; } = id;

        public string Title { get; } = title;

        public ProgramCode Code { get; } = code;

        public ProgramUuid UUID { get; } = uuid;

        public AccountName? RopUsername { get; } = ropUsername;

        public IEnumerable<AccountName> RopDeputyUsernames { get; } = ropDeputyUsernames;
    }
}