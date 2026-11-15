using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Integrations.LKP.Contract;
using TeamProject.Presentation.Scheduler.Services;

namespace TeamProject.App.Services.BackgroundServices
{
    public class PartnerOutboxService(
        TeamProjectDbContext dbContext,
        IPartnerService partnerService,
        ILogger<PartnerOutboxService> logger) : IPartnerOutboxService
    {
        public async Task Execute(CancellationToken cancellationToken = default)
        {
            var nonSentInvites = await dbContext.ProjectInstanceExpertInvites
                .Where(x => !x.SentAt.HasValue)
                .ToArrayAsync(cancellationToken);

            foreach (var invite in nonSentInvites)
            {
                var projectInstance = await dbContext.GetProjectInstanceByIdAsync(invite.InstanceId, cancellationToken);

                if (projectInstance is null)
                {
                    return;
                }

                var sent = false;
                try
                {
                    await partnerService.InviteExpertsAsync(projectInstance.ProjectId.Value, [invite.UserId], cancellationToken);
                    sent = true;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to send invite for expert {} to project {}", invite.UserId, projectInstance.ProjectId.Value);
                }

                if (sent)
                {
                    invite.MarkAsSent();
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
