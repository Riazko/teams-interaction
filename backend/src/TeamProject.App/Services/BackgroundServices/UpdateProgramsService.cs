using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.EduProgram;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.EduPrograms.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Modules.Users.Contract.Models;
using TeamProject.Presentation.Scheduler.Services;
using TeamProject.Projects.Contract;

namespace TeamProject.App.Services.BackgroundServices
{
    public class UpdateProgramsService(
        IProjectsModuleAPI projectsModule,
        IEduProgramService eduProgramService,
        IUsersModule usersModule,
        TeamProjectDbContext dbContext,
        ILogger<UpdateProgramsService> logger) : IUpdateProgramsService
    {
        public async Task UpdateProgramsAsync(CancellationToken cancellationToken = default)
        {
            var programIds1 = await eduProgramService.GetActualEduProgramIdsAsync(cancellationToken);

            var programIds2 = await projectsModule.GetProjectsProgramIdsAsync(cancellationToken);

            var programIds = programIds1.Union(programIds2).Distinct();

            var counter = 0;

            foreach (var programId in programIds)
            {
                try
                {
                    await UpdateProgramAsync(programId, cancellationToken);
                    counter++;
                }
                catch (Exception e)
                {
                    logger.LogError(e, "Failed to update program #{programId}", programId);
                }
            }

            logger.LogInformation("Updated {counter} programs", counter);
        }

        private async Task UpdateProgramAsync(ProgramId programId, CancellationToken cancellationToken)
        {
            var programExt = await eduProgramService.GetEduProgramByIdAsync(programId, cancellationToken);

            var programInt = await dbContext.Programs
                .Where(x => x.Id == programId)
                .SingleOrDefaultAsync(cancellationToken);

            if (programInt is null)
            {
                programInt = new EduProgram(programId, programExt.Title, programExt.Code, programExt.UUID);

                if (programExt.RopUsername is null)
                {
                    programInt.SetManagerId(null);
                }
                else
                {
                    var programManagerId = await GetOrCreateUserIdAsync(programExt.RopUsername, cancellationToken);

                    if (programManagerId is not null)
                    {
                        programInt.SetManagerId(programManagerId);
                    }
                }

                var programManagerAssistantIds = await GetOrCreateUsersAsync(programExt.RopDeputyUsernames, cancellationToken);

                programInt.SetAssistantIds(programManagerAssistantIds);

                dbContext.Programs.Add(programInt);
            }
            else
            {
                programInt.Update(programExt.Title, programExt.Code, programExt.UUID);

                if (programExt.RopUsername is null)
                {
                    programInt.SetManagerId(null);
                }
                else
                {
                    var programManagerId = await GetOrCreateUserIdAsync(programExt.RopUsername, cancellationToken);

                    if (programManagerId is not null)
                    {
                        programInt.SetManagerId(programManagerId);
                    }
                }

                var programManagerAssistantIds = await GetOrCreateUsersAsync(programExt.RopDeputyUsernames, cancellationToken);

                programInt.SetAssistantIds(programManagerAssistantIds);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task<UserGuid?> GetOrCreateUserIdAsync(AccountName username, CancellationToken cancellationToken)
        {
            try
            {
                return await usersModule.GetOrCreateAsync(username, cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        private async Task<IEnumerable<UserGuid>> GetOrCreateUsersAsync(IEnumerable<AccountName> usernames, CancellationToken cancellationToken)
        {
            var userIds = new List<UserGuid>();

            foreach (var username in usernames)
            {
                var ropDeputyUserId = await GetOrCreateUserIdAsync(username, cancellationToken);

                if (ropDeputyUserId is not null)
                {
                    userIds.Add(ropDeputyUserId);
                }
            }

            return userIds;
        }
    }
}
