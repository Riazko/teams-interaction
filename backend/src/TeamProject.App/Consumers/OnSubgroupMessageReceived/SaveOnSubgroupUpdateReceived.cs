using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Constants;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.Participant;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Modules.Users.Contract;
using TeamProject.Projects.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.OnSubgroupMessageReceived
{
    public class SaveOnSubgroupUpdateReceived(
        ILogger<SaveOnSubgroupUpdateReceived> logger,
        TeamProjectDbContext dbContext,
        IProjectsModuleAPI projectsModule,
        IUsersModule usersModule,
        IEventBus eventBus) : IEventHandler<SubgroupUpdateReceived>
    {
        public async Task HandleAsync(SubgroupUpdateReceived eventData, CancellationToken cancellationToken)
        {
            logger.LogTrace("Subgroup [{subgroupId}]: update received", eventData.Id);

            var project = await projectsModule.GetByThematicGroupIdAsync(eventData.ThematicGroupId, cancellationToken);

            var tGroup = project.ThematicGroups.Single(x => x.Id == eventData.ThematicGroupId);

            var instance = await GetOrCreateProjectInstanceEntityAsync(eventData.Id, project, eventData.InstanceNumber, cancellationToken);

            var subgroup = await ImportSubgroupAsync(instance, tGroup.ProgramId, eventData, cancellationToken);

            if (!instance.StudentsLocked)
            {
                var hasStudentsBefore = await HasStudentsAsync(project.Id, cancellationToken);
                await ImportParticipantsAsync(instance.Id, eventData, cancellationToken);
                var hasStudentsAfter = await HasStudentsAsync(project.Id, cancellationToken);

                if (hasStudentsBefore != hasStudentsAfter)
                {
                    await eventBus.PublishAsync(new ProjectTeamsStatusChanged(project.Id, hasStudentsAfter), cancellationToken);
                }
            }

            await eventBus.PublishAsync(new WorkspaceIndexUpdateRequested(instance.Id), cancellationToken); // TODO: найти способ избежать повторных переиндексаций одного сайта
        }

        private async Task<bool> HasStudentsAsync(ProjectId projectId, CancellationToken cancellationToken)
        {
            return await dbContext.Participants
                .AsNoTracking()
                .Join(dbContext.ProjectInstances, x => x.InstanceId, x => x.Id, (x, y) => new
                {
                    x.StudentId,
                    y.ProjectId,
                })
                .Where(x => x.ProjectId == projectId)
                .AnyAsync(cancellationToken);
        }

        /// <summary>
        /// Найти либо создать сущность "экземпляр проекта" и вернуть ее
        /// </summary>
        private async Task<ProjectInstance> GetOrCreateProjectInstanceEntityAsync(SubgroupId subgroupId, Projects.Contract.Models.Project project, InstanceNumber instanceNumber, CancellationToken cancellationToken)
        {
            var instance = await dbContext.ProjectInstances
                .AsNoTracking()
                .Where(x => x.ProjectId == project.Id)
                .Where(x => x.Number == instanceNumber)
                .SingleOrDefaultAsync(cancellationToken);

            if (instance is null)
            {
                instance = ProjectInstance.Create(project.Id, instanceNumber, project.EduPeriod, project.Kind, project.ThematicGroups.Where(x => x.IsMain).First().Id);

                dbContext.ProjectInstances.Add(instance);

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogTrace("Subgroup [{subgroupId}]: project instance [{instanceId}] created", subgroupId, instance.Id);
            }

            return instance;
        }

        /// <summary>
        /// Импортировать сведения о подгруппе
        /// </summary>
        private async Task<Subgroup> ImportSubgroupAsync(ProjectInstance instance, ProgramId programId, SubgroupUpdateReceived srcSubgroup, CancellationToken cancellationToken)
        {
            var subgroup = await dbContext.Subgroups
                .IgnoreQueryFilters()
                .Where(x => x.Id == srcSubgroup.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (subgroup is null)
            {
                logger.LogTrace("Subgroup [{subgroupId}]: created", srcSubgroup.Id);

                subgroup = new Subgroup(srcSubgroup.Id, srcSubgroup.EduPeriod, instance.ProjectId, srcSubgroup.ThematicGroupId, instance);

                var program = await dbContext.Programs
                    .AsNoTracking()
                    .Where(x => x.Id == programId)
                    .SingleOrDefaultAsync(cancellationToken);

                if (program is not null && program.ManagerId is not null)
                {
                    subgroup.SetCreator(program.ManagerId);
                }

                dbContext.Subgroups.Add(subgroup);
            }
            else
            {
                subgroup.SetEduPeriod(srcSubgroup.EduPeriod);
                subgroup.SetProjectAndThematicGroupIds(instance.ProjectId, srcSubgroup.ThematicGroupId);
                subgroup.SetInstance(instance);

                if (subgroup.CreatorId is null)
                {
                    var program = await dbContext.Programs
                        .AsNoTracking()
                        .Where(x => x.Id == programId)
                        .SingleOrDefaultAsync(cancellationToken);

                    if (program is not null && program.ManagerId is not null)
                    {
                        subgroup.SetCreator(program.ManagerId);
                    }
                }

                dbContext.Entry(subgroup).Property(HiddenEntityField.IS_DELETED).CurrentValue = false;

                if (srcSubgroup.CuratorId is null)
                {
                    subgroup.RemoveCurator();

                    if (subgroup.CuratorId is not null)
                    {
                        logger.LogTrace("Subgroup [{subgroupId}]: curator deleted", srcSubgroup.Id);
                    }
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            if (srcSubgroup.CuratorId is not null)
            {
                try
                {
                    var curatorUserId = await usersModule.GetOrCreateAsync(srcSubgroup.CuratorId, cancellationToken);

                    if (subgroup.CuratorId != curatorUserId)
                    {
                        subgroup.SetCurator(curatorUserId);

                        await dbContext.SaveChangesAsync(cancellationToken);

                        logger.LogTrace("Подгруппа [{subgroupId}]: куратор [{curatorUserId}] назначен", srcSubgroup.Id, curatorUserId);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Subgroup [{subgroupId}]: произошла ошибка, куратор [{curatorUserId}] не был назначен", srcSubgroup.Id, srcSubgroup.CuratorId);
                }
            }

            return subgroup;
        }

        /// <summary>
        /// Импортировать сведения о студентах подгруппы
        /// </summary>
        private async Task ImportParticipantsAsync(InstanceId instanceId, SubgroupUpdateReceived eventData, CancellationToken cancellationToken)
        {
            var participants = await dbContext.Participants
                .Where(x => x.SubgroupId == eventData.Id)
                .ToArrayAsync(cancellationToken);

            int allCounter = 0;
            int addCounter = 0;

            foreach (var srcStudent in eventData.Students)
            {
                var participantsForStudent = participants.Where(x => x.StudentId == srcStudent.StudentId);

                var participant = participantsForStudent.FirstOrDefault();

                if (1 < participantsForStudent.Count())
                {
                    foreach (var participantForDeletion in participantsForStudent)
                    {
                        if (participantForDeletion.Id != participant!.Id)
                        {
                            await ClearTaskExecutor(participantForDeletion.Id, cancellationToken);

                            dbContext.Participants.Remove(participantForDeletion);
                        }
                    }
                    await dbContext.SaveChangesAsync(cancellationToken);
                }

                if (participant is null)
                {
                    try
                    {
                        var studentUserId = await usersModule.GetOrCreateAsync(srcStudent.StudentId, cancellationToken);

                        participant = new Participant(instanceId, studentUserId, srcStudent.StudentId, eventData.ThematicGroupId, eventData.Id, srcStudent.GroupId, srcStudent.GroupName);

                        dbContext.Participants.Add(participant);

                        await dbContext.SaveChangesAsync(cancellationToken);

                        addCounter++;

                        logger.LogTrace("Подгруппа [{subgroupId}]: студент [{studentId}] добавлен", eventData.Id, srcStudent.StudentId);

                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Подгруппа [{studentId}]: произошла ошибка, студент [{studentId}] не был добавлен", eventData.Id, srcStudent.StudentId);
                    }
                }

                if (participant is not null)
                {
                    participant.SetThematicGroupId(eventData.ThematicGroupId);
                    participant.SetGroupInfo(srcStudent.GroupId, srcStudent.GroupName);
                    participant.SetRunpId(srcStudent.RunpId);

                    dbContext.Entry(participant).Property(HiddenEntityField.IS_DELETED).CurrentValue = false;

                    await dbContext.SaveChangesAsync(cancellationToken);

                    allCounter++;
                }
            }

            int updCounter = allCounter - addCounter;

            var studentIds = eventData.Students.Select(x => x.StudentId);

            var delCounter = 0;

            foreach (var participant in participants)
            {
                if (!studentIds.Contains(participant.StudentId))
                {
                    await ClearTaskExecutor(participant.Id, cancellationToken);

                    dbContext.Participants.Remove(participant);
                    delCounter++;
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            if (0 < addCounter || 0 < updCounter || 0 < delCounter)
            {
                logger.LogTrace("Subgroup [{subgroupId}]: created {addCounter}, updated {updCounter}, deleted {delCounter} students", eventData.Id, addCounter, updCounter, delCounter);
            }
        }

        private async Task ClearTaskExecutor(ParticipantId participantId, CancellationToken cancellationToken)
        {
            await dbContext.Tasks
                .Where(x => x.ExecutorParticipantId == participantId)
                .ExecuteUpdateAsync(x => x.SetProperty(p => p.ExecutorParticipantId, p => null), cancellationToken);
        }
    }
}
