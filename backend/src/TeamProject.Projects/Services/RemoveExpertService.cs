using Microsoft.Extensions.Logging;
using System.Text.Json;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Projects.Domain.Interfaces;

namespace TeamProject.Projects.Services
{
    internal class RemoveExpertService(
        IProjectRepository projectRepository,
        ILogger<RemoveExpertService> logger)
    {
        public async Task<bool> RemoveExpertAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                var projectId = new ProjectId(jsonDoc.RootElement.GetProperty("project_id").GetInt32());
                var personId = new UserGuid(jsonDoc.RootElement.GetProperty("user").GetProperty("person_id").GetGuid());

                var projectEntity = await projectRepository.GetByIdAsync(projectId, cancellationToken);

                if (projectEntity is not null)
                {
                    projectEntity.RemoveExpert(personId);

                    await projectRepository.SaveChangesAsync(cancellationToken);

                    logger.LogInformation("Expert [{personId}] has been removed from the project [{projectId}]", personId, projectId);
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с данными об удаленном эксперте проекта");

                return false;
            }
        }
    }
}
