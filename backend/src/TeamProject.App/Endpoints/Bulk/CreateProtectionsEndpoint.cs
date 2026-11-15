using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Bulk
{
    public class CreateProtectionsEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPost("/api/v2/protections", HandleAsync)
                .RequireAuthorization()
                .WithTags("protections");
        }

        private class SaveProtectionsRequest
        {
            public IEnumerable<InstanceId>? ProjectInstanceIds { get; set; }
            public DateOnly? Date { get; set; }
            public TimeOnly? BeginTime { get; set; }
            public TimeOnly? EndTime { get; set; }
            public string? Description { get; set; }
            public string? Location { get; set; }
            public bool? Online { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromBody] SaveProtectionsRequest requestDTO,
            TeamProjectDbContext dbContext,
            IAuthenticatedUser user,
            CancellationToken cancellationToken)
        {
            if (requestDTO.ProjectInstanceIds is null)
            {
                return Results.BadRequest(new FailureDTO("Не указаны идентификаторы экземпляров проектов"));
            }

            List<string> validationErrors = [];

            if (string.IsNullOrEmpty(requestDTO.Location))
            {
                validationErrors.Add("Не указано место проведения");
            }

            if (!requestDTO.Date.HasValue)
            {
                validationErrors.Add("Не указана дата");
            }

            if (!requestDTO.BeginTime.HasValue)
            {
                validationErrors.Add("Не указано время начала");
            }

            if (!requestDTO.EndTime.HasValue)
            {
                validationErrors.Add("Не указано время окончания");
            }

            if (requestDTO.BeginTime.HasValue && requestDTO.EndTime.HasValue && requestDTO.EndTime.Value < requestDTO.BeginTime.Value)
            {
                validationErrors.Add("Время начала не может быть позже времени окончания");
            }

            if (!requestDTO.Online.HasValue)
            {
                validationErrors.Add("Не указан формат проведения (очно/онлайн)");
            }

            if (0 < validationErrors.Count)
            {
                return Results.BadRequest(new FailureDTO(string.Join(";\n", validationErrors)));
            }

            foreach (var instanceId in requestDTO.ProjectInstanceIds)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

                if (projectInstance is null)
                {
                    return Results.NotFound();
                }

                if (!projectInstance.HasPermissionToSaveProjectProtection(user))
                {
                    return Results.Forbid();
                }

                if (projectInstance.Completed)
                {
                    return Results.UnprocessableEntity(new FailureDTO("Ведомость проекта уже закрыта"));
                }

                var protectionDate = requestDTO.Date!.Value;
                var protectionTimeRange = new TimeRange(requestDTO.BeginTime!.Value, requestDTO.EndTime!.Value);
                var isOnlineProtection = requestDTO.Online ?? false;
                var protectionLocation = requestDTO.Location!;

                var protection = projectInstance.GetProtection();

                if (await protection.ExistsAsync(cancellationToken))
                {
                    await protection.UpdateAsync(protectionDate, protectionTimeRange, isOnlineProtection, protectionLocation, requestDTO.Description, cancellationToken);
                }
                else
                {
                    await protection.CreateAsync(user.Guid, protectionDate, protectionTimeRange, isOnlineProtection, protectionLocation, requestDTO.Description, cancellationToken);

                    Dictionary<UserGuid, UserRoleInProject> invitedUsers = [];

                    if (projectInstance.Project.CustomerUserGuid is not null)
                    {
                        invitedUsers.Add(projectInstance.Project.CustomerUserGuid, UserRoleInProject.Customer);
                    }

                    foreach (var expert in projectInstance.Experts)
                    {
                        invitedUsers.TryAdd(new UserGuid(expert.PersonId), UserRoleInProject.Expert);
                    }

                    if (projectInstance.ThematicGroups.Main.Program.ManagerId is not null)
                    {
                        invitedUsers.TryAdd(projectInstance.ThematicGroups.Main.Program.ManagerId, UserRoleInProject.ProgramHead);
                    }

                    if (projectInstance.ThematicGroups.Main.CuratorId is not null)
                    {
                        invitedUsers.TryAdd(projectInstance.ThematicGroups.Main.CuratorId, UserRoleInProject.Curator);
                    }

                    foreach (var tGroup in projectInstance.ThematicGroups.Additional)
                    {
                        if (tGroup.Program.ManagerId is not null)
                        {
                            invitedUsers.TryAdd(tGroup.Program.ManagerId, UserRoleInProject.ProgramHead);
                        }
                        if (tGroup.CuratorId is not null)
                        {
                            invitedUsers.TryAdd(tGroup.CuratorId, UserRoleInProject.Curator);
                        }
                    }

                    foreach (var student in projectInstance.GetParticipants())
                    {
                        invitedUsers.TryAdd(student.UserGuid, UserRoleInProject.Student);
                    }

                    foreach (var (invitedUserId, invitedUserRole) in invitedUsers)
                    {
                        if (invitedUserId != user.Guid)
                        {
                            dbContext.ProjectInstanceProtectionInvites.Add(new ProjectInstanceProtectionInvite(instanceId, invitedUserId, invitedUserRole));
                        }
                    }
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        }
    }
}
