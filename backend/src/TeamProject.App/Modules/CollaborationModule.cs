using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Collaboration.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Modules
{
    public class CollaborationModule(
        TeamProjectDbContext dbContext,
        IEventBus eventBus,
        ILogger<CollaborationModule> logger) : ICollaborationModule
    {
        public async Task<bool> SavePublicationResponseAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                var instanceId = new InstanceId(jsonDoc.RootElement.GetProperty("instanceId").GetGuid());

                var publish = jsonDoc.RootElement.GetProperty("publish").GetBoolean();
                var comment = jsonDoc.RootElement.GetProperty("comment").GetString();

                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

                if (projectInstance is null)
                {
                    return false;
                }

                projectInstance.SetPermissionToPublish(publish, comment);

                await dbContext.SaveChangesAsync(cancellationToken);
                await eventBus.PublishAsync(new ProjectInstanceResultChanged(instanceId.Value), cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с данными о разрешении на публикацию результатов");

                return false;
            }
            return true;
        }

        public async Task<bool> SaveProjectInstanceReviewAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                var feedbackJsonElement = jsonDoc.RootElement.GetProperty("feedback");
                var roleName = feedbackJsonElement.GetProperty("role").GetString() ?? throw new ArgumentException("Role is empty");

                var instanceId = new InstanceId(jsonDoc.RootElement.GetProperty("instanceId").GetGuid());
                var personId = feedbackJsonElement.GetProperty("personId").GetGuid();
                var personName = feedbackJsonElement.GetProperty("fullName").GetString() ?? throw new ArgumentException("Person full name is empty");
                var role = roleName.ToLower();
                var jobPosition = feedbackJsonElement.GetProperty("position").GetString();
                var organizationLogoUrl = feedbackJsonElement.GetProperty("logo").GetString();
                var feedback = feedbackJsonElement.GetProperty("text").GetString();

                var entity = await dbContext.ProjectInstanceExternalFeedbacks
                    .Where(x => x.InstanceId == instanceId)
                    .Where(x => x.PersonId == personId)
                    .Where(x => x.Role == role)
                    .SingleOrDefaultAsync(cancellationToken);

                if (entity is null)
                {
                    entity = new ProjectInstanceExternalFeedback()
                    {
                        InstanceId = instanceId,
                        Role = role,
                        PersonId = personId,
                        PersonName = personName,
                        JobPosition = jobPosition,
                        OrganizationLogoUrl = organizationLogoUrl,
                        Feedback = feedback,
                        UpdatedAt = DateTime.UtcNow,
                    };
                    dbContext.ProjectInstanceExternalFeedbacks.Add(entity);
                }
                else
                {
                    entity.PersonName = personName;
                    entity.JobPosition = jobPosition;
                    entity.OrganizationLogoUrl = organizationLogoUrl;
                    entity.Feedback = feedback;
                    entity.UpdatedAt = DateTime.UtcNow;
                }
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с отзывом на проект");

                return false;
            }
            return true;
        }
    }
}
