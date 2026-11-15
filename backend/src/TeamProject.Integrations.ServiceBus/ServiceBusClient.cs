using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Integrations.ServiceBus.Implementation;
using TeamProject.Integrations.ServiceBus.Messages.Outgoing;

namespace TeamProject.Integrations.ServiceBus
{
    internal class ServiceBusClient(IServiceBusPublisherSettings settings, ServiceBusOutbox outbox) : IServiceBusClient
    {
        public async Task SendOnProjectInstanceProtectionCreatedAsync(
            InstanceId instanceId,
            string projectTitle,
            InstanceNumber instanceNumber,
            ProtectionCreated eventData,
            AccountName author,
            AccountName? teamlead,
            IEnumerable<AccountName> invitedUsers,
            CancellationToken cancellationToken = default)
        {
            var command = new CreateProtectionMessage(instanceId, projectTitle, instanceNumber, eventData, author, teamlead, invitedUsers);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Partners), cancellationToken);
        }

        public async Task SendOnProjectInstanceProtectionChangedAsync(
            InstanceId instanceId,
            string projectTitle,
            InstanceNumber instanceNumber,
            ProtectionChanged eventData,
            AccountName author,
            AccountName? teamlead,
            IEnumerable<AccountName> invitedUsers,
            CancellationToken cancellationToken = default)
        {
            var command = new ChangeProtectionMessage(instanceId, projectTitle, instanceNumber, eventData, author, teamlead, invitedUsers);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Partners), cancellationToken);
        }

        public async Task SendProjectInstanceResultToCustomerForApprovalAsync(InstanceId instanceId, ProjectId projectId, InstanceNumber instanceNumber, CancellationToken cancellationToken = default)
        {
            var command = new RequestAgreementMessage(instanceId, projectId, instanceNumber);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Partners), cancellationToken);
        }

        public async Task CreateCertificateForStudentAsync(StudentId studentId, CancellationToken cancellationToken = default)
        {
            var command = new CreateCertificateMessage(studentId);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Certificates), cancellationToken);
        }

        public async Task SendOnShowcaseSiteVisibilityChangedAsync(
            InstanceId projectInstanceId,
            ShowcaseType showcaseType,
            bool isPublished,
            CancellationToken cancellationToken = default)
        {
            var command = new ChangeShowcaseMessage(projectInstanceId, showcaseType, isPublished);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Certificates), cancellationToken);
        }

        public async Task SendOnCompetencyBasedRoleCreatedAsync(
            ThematicGroupId thematicGroupId,
            string roleName,
            CancellationToken cancellationToken = default)
        {
            var command = new CreateCompetenceRoleMessage(thematicGroupId, roleName);

            await outbox.EnqueueAsync(command.GetOutgoingMessage(settings.Channels.Partners), cancellationToken);
        }
    }
}
