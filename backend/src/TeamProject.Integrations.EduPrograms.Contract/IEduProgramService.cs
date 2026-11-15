using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Integrations.EduPrograms.Contract.Models;

namespace TeamProject.Integrations.EduPrograms.Contract
{
    public interface IEduProgramService
    {
        public Task<IEnumerable<ProgramId>> GetActualEduProgramIdsAsync(CancellationToken cancellationToken = default);

        public Task<IEduProgram> GetEduProgramByIdAsync(ProgramId programId, CancellationToken cancellationToken = default);
    }
}
