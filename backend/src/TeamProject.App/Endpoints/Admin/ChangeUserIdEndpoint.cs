//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using TeamProject.App.Infrastructure.DB.Data;
//using TeamProject.Core.Domain.Auth;
//using TeamProject.Domain.ValueObjects.User;
//using TeamProject.Shared;

//namespace TeamProject.App.Endpoints.Admin
//{
//    /// <summary>
//    /// Заменить указанного пользователя на другого во всех ссылающихся на него сущностях
//    /// </summary>
//    public class ChangeUserIdEndpoint : IEndpoint
//    {
//        public void Register(IEndpointRouteBuilder builder)
//        {
//            builder
//                .MapPost("/api/v2/users/{oldUserId}/replace-with/{newUserId}", HandleAsync)
//                .RequireAuthorization()
//                .WithTags("admin");
//        }

//        /// <param name="oldUserId">
//        /// Пользователь, ссылки на которого будут удалены
//        /// </param>
//        /// <param name="newUserId">
//        /// Пользователь, ссылки на которого будут созданы
//        /// </param>
//        private static async Task<IResult> HandleAsync(
//            [FromRoute] UserId oldUserId,
//            [FromRoute] UserId newUserId,
//            TeamProjectDbContext dbContext,
//            IAuthenticatedUser user,
//            CancellationToken cancellationToken)
//        {
//            if (!user.GetOriginalUser().IsAdmin)
//            {
//                return Results.Forbid();
//            }

//            return Results.Ok(await ExecuteAsync(dbContext, oldUserId, newUserId, cancellationToken));
//        }

//        private static async Task<List<string>> ExecuteAsync(TeamProjectDbContext dbContext, UserId oldUserId, UserId newUserId, CancellationToken cancellationToken)
//        {
//            var report = new List<string>();
//            int affectedRows = 0;

//            affectedRows = await dbContext.FeedbacksFromStudents
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Отзывов от студентов: {affectedRows}");

//            affectedRows = await dbContext.Notifications
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Уведомлений: {affectedRows}");

//            affectedRows = await dbContext.Documents
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов документов: {affectedRows}");

//            affectedRows = await dbContext.EstimationsFromCuratorToStudent
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Оценок куратора студенту: {affectedRows}");

//            affectedRows = await dbContext.EstimationsFromStudentToCurator
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Оценок студента куратору: {affectedRows}");

//            affectedRows = await dbContext.EstimationsFromStudentToStudent
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Оценок студента студенту: {affectedRows}");

//            affectedRows = await dbContext.Events
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов встреч: {affectedRows}");

//            affectedRows = await dbContext.Database.ExecuteSqlRawAsync(
//                @"UPDATE ""pe_event"" 
//                SET ""participants"" = array_to_string(array_replace(string_to_array(""participants"", ';'), {0}::text, {1}::text), ';')
//                WHERE {0}::text = ANY(string_to_array(""participants"", ';'));",
//                oldUserId.ToString(),
//                newUserId.ToString());

//            report.Add($"Заместителей РОПов: {affectedRows}");

//            affectedRows = await dbContext.Iterations
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов итераций: {affectedRows}");

//            affectedRows = await dbContext.Iterations
//                .IgnoreQueryFilters()
//                .Where(x => x.PublishedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.PublishedByUserId, newUserId), cancellationToken);

//            report.Add($"Опубликовавших итераций: {affectedRows}");

//            affectedRows = await dbContext.Participants
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Студентов: {affectedRows}");

//            affectedRows = await dbContext.DiscussionMessages
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Сообщений в обсуждениях: {affectedRows}");

//            affectedRows = await dbContext.Subgroups
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatorUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatorUserId, newUserId), cancellationToken);

//            report.Add($"Создателей подгрупп: {affectedRows}");

//            affectedRows = await dbContext.Subgroups
//                .IgnoreQueryFilters()
//                .Where(x => x.CuratorUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CuratorUserId, newUserId), cancellationToken);

//            report.Add($"Кураторов подгрупп: {affectedRows}");

//            affectedRows = await dbContext.Tasks
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов задач: {affectedRows}");

//            affectedRows = await dbContext.TaskAttachments
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов приложений к задачам: {affectedRows}");

//            affectedRows = await dbContext.TaskComments
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов комментариев к задачам: {affectedRows}");

//            affectedRows = await dbContext.TaskStateChanges
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов перемещений задач: {affectedRows}");

//            affectedRows = await dbContext.Programs
//                .IgnoreQueryFilters()
//                .Where(x => x.RopUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.RopUserId, newUserId), cancellationToken);

//            report.Add($"РОПов: {affectedRows}");

//            affectedRows = await dbContext.Database.ExecuteSqlRawAsync(
//                @"UPDATE ""program"" 
//                SET ""rop_deputy_user_ids"" = array_to_string(array_replace(string_to_array(""rop_deputy_user_ids"", ','), {0}::text, {1}::text), ',')
//                WHERE {0}::text = ANY(string_to_array(""rop_deputy_user_ids"", ','));",
//                oldUserId.ToString(),
//                newUserId.ToString());

//            report.Add($"Заместителей РОПов: {affectedRows}");

//            affectedRows = await dbContext.Projects
//                .IgnoreQueryFilters()
//                .Where(x => x.CustomerUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CustomerUserId, newUserId), cancellationToken);

//            report.Add($"Заказчиков: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstances
//                .IgnoreQueryFilters()
//                .Where(x => x.ExternalCuratorUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.ExternalCuratorUserId, newUserId), cancellationToken);

//            report.Add($"Внешних кураторов экземпляров проектов: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceExperts
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Экспертов экземпляров проектов: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceFeedbacksForStudents
//                .IgnoreQueryFilters()
//                .Where(x => x.AuthorId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.AuthorId, newUserId), cancellationToken);

//            report.Add($"Авторов отзывов на студентов: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceProtections
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов защит: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceProtectionFeedbacks
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Авторов отзывов на защиту: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceProtectionInvites
//                .IgnoreQueryFilters()
//                .Where(x => x.InvitedUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.InvitedUserId, newUserId), cancellationToken);

//            report.Add($"Приглашений на защиту: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstanceProtocols
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов протоколов экземпляров проектов: {affectedRows}");

//            affectedRows = await dbContext.ProjectInstancePublications
//                .IgnoreQueryFilters()
//                .Where(x => x.UserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.UserId, newUserId), cancellationToken);

//            report.Add($"Опубликовавших результаты экземпляров проектов: {affectedRows}");

//            affectedRows = await dbContext.SubgroupProtocols
//                .IgnoreQueryFilters()
//                .Where(x => x.CreatedByUserId == oldUserId)
//                .ExecuteUpdateAsync(x => x.SetProperty(p => p.CreatedByUserId, newUserId), cancellationToken);

//            report.Add($"Авторов протоколов подгрупп: {affectedRows}");

//            return report;
//        }
//    }
//}
