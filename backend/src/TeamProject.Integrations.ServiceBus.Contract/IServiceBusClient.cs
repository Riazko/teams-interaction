using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Showcase;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Integrations.ServiceBus.Contract
{
    public interface IServiceBusClient
    {
        /// <summary>
        /// Отправить результаты проекта на согласование заказчику
        /// </summary>
        Task SendProjectInstanceResultToCustomerForApprovalAsync(
            InstanceId instanceId,
            ProjectId projectId,
            InstanceNumber instanceNumber,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Отправить сведения о проекте и оценку за проект для формирования сертификата для заданного студента
        /// </summary>
        Task CreateCertificateForStudentAsync(
            StudentId studentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Отправить уведомление о том, что была создана защита проекта
        /// </summary>
        Task SendOnProjectInstanceProtectionCreatedAsync(
            InstanceId instanceId,
            string projectTitle,
            InstanceNumber instanceNumber,
            ProtectionCreated eventData,
            AccountName author,
            AccountName? teamlead,
            IEnumerable<AccountName> invitedUsers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Отправить уведомление о том, что защита проекта была изменена
        /// </summary>
        Task SendOnProjectInstanceProtectionChangedAsync(
            InstanceId instanceId,
            string projectTitle,
            InstanceNumber instanceNumber,
            ProtectionChanged eventData,
            AccountName author,
            AccountName? teamlead,
            IEnumerable<AccountName> invitedUsers,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Отправить уведомление о том, что сайт-визитка проекта была опубликован/скрыт на заданном портале
        /// </summary>
        Task SendOnShowcaseSiteVisibilityChangedAsync(
            InstanceId projectInstanceId,
            ShowcaseType showcaseType,
            bool isPublished,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Отправить уведомление о том, что создана новая компетентностная роль
        /// </summary>
        Task SendOnCompetencyBasedRoleCreatedAsync(
            ThematicGroupId thematicGroupId,
            string roleName,
            CancellationToken cancellationToken = default);
    }
}
