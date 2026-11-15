using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Integrations.EduPrograms.Contract.Models
{
    public interface IEduProgram
    {
        public ProgramId Id { get; }

        public string Title { get; }

        public ProgramCode Code { get; }

        public ProgramUuid UUID { get; }

        public AccountName? RopUsername { get; }

        public IEnumerable<AccountName> RopDeputyUsernames { get; }
    }
}
