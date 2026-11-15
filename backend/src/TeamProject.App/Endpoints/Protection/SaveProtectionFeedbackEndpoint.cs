using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Organization;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Integrations.Notifications.Contract;
using TeamProject.Modules.Users.Contract;
using TeamProject.Shared;
using TeamProject.Shared.DTO.Outgoing;

namespace TeamProject.App.Endpoints.Protection
{
    public class SaveProtectionFeedbackEndpoint : IEndpoint
    {
        public void Register(IEndpointRouteBuilder builder)
        {
            builder
                .MapPut("/api/v2/workspaces/{id}/protection/feedback", HandleAsync)
                .RequireAuthorization()
                .WithTags("workspaces")
                .WithSummary("Сохранить отзыв о защите проекта")
                .Produces(StatusCodes.Status204NoContent);
        }

        private class SaveProtectionFeedbackRequest
        {
            public int? Score { get; set; }
            public int? Stars { get; set; }
            public string? Feedback { get; set; }
            public bool? AllowToPublish { get; set; }
        }

        private static async Task<IResult> HandleAsync(
            [FromRoute] InstanceId id,
            [FromBody] SaveProtectionFeedbackRequest requestDTO,
            IAuthenticatedUser user,
            TeamProjectDbContext dbContext,
            INotificationService notificationService,
            IUsersModule usersModule,
            ILogger<SaveProtectionFeedbackEndpoint> logger,
            CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(id, cancellationToken);

            if (projectInstance is null)
            {
                return Results.NotFound();
            }

            var isCustomer = projectInstance.IsUserTheCustomer(user.Guid);
            var isExpert = projectInstance.IsUserAnExpert(user.Guid);

            var canSave = isCustomer || isExpert;

            if (!canSave)
            {
                return Results.Forbid();
            }

            var allowToPublish = requestDTO.AllowToPublish ?? false;
            var created = false;

            var feedback = await dbContext.ProjectInstanceProtectionFeedbacks
                .Where(x => x.InstanceId == id)
                .Where(x => x.CreatorId == user.Guid)
                .SingleOrDefaultAsync(cancellationToken);

            if (feedback is null)
            {
                if (requestDTO.Score is null)
                {
                    return Results.BadRequest(new FailureDTO("Не указана оценка"));
                }

                var userRole = isCustomer ? UserRoleInProject.Customer : UserRoleInProject.Expert;

                feedback = new ProjectInstanceProtectionFeedback(id, user.Guid, userRole, requestDTO.Score.Value);

                dbContext.ProjectInstanceProtectionFeedbacks.Add(feedback);
                created = true;
            }

            if (requestDTO.Score.HasValue)
            {
                if (requestDTO.Score < 0 || 100 < requestDTO.Score)
                {
                    return Results.BadRequest(new FailureDTO("Оценка результатов команды должна быть в диапазоне от 0 до 100"));
                }

                feedback.Score = requestDTO.Score.Value;
            }

            if (requestDTO.Stars.HasValue)
            {
                if (requestDTO.Stars.Value < 0 || 5 < requestDTO.Stars.Value)
                {
                    return Results.BadRequest(new FailureDTO("Оценка уровня подготовки команды должна быть в диапазоне от 0 до 5"));
                }

                feedback.Stars = requestDTO.Stars;
            }

            if ((requestDTO.Stars.HasValue || !string.IsNullOrEmpty(requestDTO.Feedback)) && !allowToPublish)
            {
                return Results.BadRequest(new FailureDTO("Предоставьте согласие на передачу введенной информации"));
            }

            feedback.Feedback = requestDTO.Feedback;
            feedback.AllowToPublish = allowToPublish;

            if (isCustomer && !projectInstance.Project.CustomerOrganizationTitle.IsURFU)
            {
                feedback.IsPartner = true;
            }
            else if (isExpert)
            {
                var expert = projectInstance.Experts
                    .Where(x => x.PersonId == user.Guid.Value)
                    .FirstOrDefault();

                if (expert is not null && expert.OrganizationName != OrganizationName.URFU_NAME)
                {
                    feedback.IsPartner = true;
                }
            }

            /*
             * Реализация задачи https://task-dit.urfu.ru/issue/LKP_TeamProject-386
             */
            if (isCustomer && !string.IsNullOrWhiteSpace(requestDTO.Feedback))
            {
                var customerFeedback = await dbContext.ProjectInstanceExternalFeedbacks
                    .Where(x => x.InstanceId == projectInstance.Id)
                    .Where(x => x.Role == "customer")
                    .SingleOrDefaultAsync(cancellationToken);

                if (customerFeedback is null)
                {
                    var customer = await usersModule.GetPersonByGuidAsync(user.Guid, cancellationToken);

                    if (customer is not null)
                    {
                        customerFeedback = new ProjectInstanceExternalFeedback()
                        {
                            InstanceId = projectInstance.Id,
                            Role = "customer",
                            PersonId = customer.Guid.Value,
                            PersonName = customer.FullName,
                            Feedback = requestDTO.Feedback,
                            UpdatedAt = DateTime.UtcNow,
                        };
                        dbContext.ProjectInstanceExternalFeedbacks.Add(customerFeedback);
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(customerFeedback.Feedback))
                    {
                        customerFeedback.Feedback = requestDTO.Feedback;
                    }
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            // TODO: уведомлять асинхронно в обработчике события
            if (created)
            {
                try
                {
                    var authorRole = isCustomer ? "Заказчик" : "Эксперт";
                    var author = await usersModule.GetPersonByGuidAsync(user.Guid, cancellationToken);
                    var message = BuildMessage(authorRole, author!.FullName, projectInstance.Project.Title);
                    var notification = new NotificationMessage("Получен отзыв от партнера", message);

                    foreach (var student in projectInstance.GetParticipants())
                    {
                        var person = await student.GetPersonAsync(cancellationToken);

                        await notificationService.NotifyAsync(person.Account.ToString(), notification, NotificationChannel.MobileApp | NotificationChannel.Email, cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to notify student(s) of project {id} about feedback from customer or expert", id);
                }
            }

            return Results.NoContent();
        }

        private static string BuildMessage(string authorRole, string authorName, string projectTitle)
        {
            var message =
                "<p>{{ polite_name }}!<p>\n" +
                $"<p>{authorRole} {authorName} оставил отзыв по результатам проекта \"{projectTitle}\".</p>\n" +
                "<p>Ознакомиться с ним вы можете в мобильном приложении \"УрФУ.Учеба\" в разделе “Проектное обучение”.</p>\n" +
                "<p>Там же поделитесь своими впечатлениями по проекту: оцените вовлеченность Заказчика и куратора, влияние проекта на ваше профессиональное развитие.</p>\n" +
                "<p>Если вы хотите продолжить свой карьерный трек у этого партнера, отметьте интерес в своем отзыве.</p>\n" +
                "<p>Ваш голос важен, чтобы сделать Проектное обучение лучше!</p>\n" +
                "<p>Мобильное приложение \"УрФУ. Учёба\"<br />\n" +
                    "<a href=\"https://play.google.com/store/apps/details?id=com.ustasapp\">Google Play</a>, " +
                    "<a href=\"https://apps.rustore.ru/app/com.ustasapp\">RuStore</a>, " +
                    "<a href=\"https://apps.apple.com/ru/app/%D1%83%D1%80%D1%84%D1%83-%D1%83%D1%87%D0%B5%D0%B1%D0%B0/id1471974222\">AppStore</a></p>";

            return message;
        }
    }
}
