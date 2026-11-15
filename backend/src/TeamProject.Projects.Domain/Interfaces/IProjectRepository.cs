using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Domain.Entities;

namespace TeamProject.Projects.Domain.Interfaces
{
    public interface IProjectRepository
    {
        public void Add(ProjectEntity entity);
        public void Remove(ProjectEntity entity);

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        public Task<ProjectEntity?> GetByIdAsync(ProjectId id, CancellationToken cancellationToken = default);

        public Task<ProjectEntity?> GetByThematicGroupIdAsync(ThematicGroupId thematicGroupId, CancellationToken cancellationToken = default);

        public Task<IEnumerable<ProjectId>> GetProjectIdsByCustomerOrgIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default);
        public Task<IEnumerable<ProjectId>> GetProjectIdsByExpertOrgIdAsync(OrganizationId organizationId, CancellationToken cancellationToken = default);
        public Task<IEnumerable<ProjectId>> GetProjectIdsByCustomerPersonIdAsync(UserGuid personId, CancellationToken cancellationToken = default);
        public Task<IEnumerable<ProjectId>> GetProjectIdsByExpertPersonIdAsync(UserGuid personId, CancellationToken cancellationToken = default);

        public Task<IEnumerable<ProgramId>> GetProjectsProgramIdsAsync(CancellationToken cancellationToken = default);
    }
}
