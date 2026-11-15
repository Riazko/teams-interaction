using Microsoft.EntityFrameworkCore;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.App.Repositories;
using TeamProject.App.Services.GradingServices;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Notification;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Services.NotifingServices
{
    public class NotifyAboutGradingPeriodEndsService(
        TeamProjectDbContext dbContext,
        INotificationRepository notificationRepository,
        ConvertScoresService convertScoresService)
    {
        public async Task NotifyAboutGradingPeriodEndsAsync(CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var gradingEndDate = today.AddDays(Iteration.DAYS_BEFORE_ITERATION_GRADING_END_FOR_NOTIFICATION);

            var iterationIds = await dbContext.Iterations
                .AsNoTracking()
                .Where(x => x.GradingPeriodEnding == gradingEndDate)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            foreach (var iterationId in iterationIds)
            {
                await ProcessOneIterationAsync(gradingEndDate, iterationId, cancellationToken);
            }
        }

        private async Task ProcessOneIterationAsync(DateOnly gradingEndDate, IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            foreach (var userId in await GetCuratorsWhoDidNotGradeStudentsAsync(projectInstance, iterationId, cancellationToken))
            {
                var msg = $"Вы не выставили оценки. {gradingEndDate:dd.MM.yyyy} - крайний срок оценки итерации \"{iteration.Title}\"";

                var notification = new Notification(userId, projectInstance.Id, NotificationType.NOTIFICATION_FOR_CURATOR_THAT_DIDNT_GRADE_STUDENTS, msg);

                await notificationRepository.AddAsync(notification, cancellationToken);
            }

            foreach (var userId in await GetStudentsWhoDidNotGradeStudentsAsync(projectInstance, iterationId, cancellationToken))
            {
                var msg = $"Внимание! {gradingEndDate:dd.MM.yyyy} - Крайний срок оценки итерации \"{iteration.Title}\". Вы выставили не все оценки";

                var notification = new Notification(userId, projectInstance.Id, NotificationType.NOTIFICATION_FOR_STUDENT_THAT_DIDNT_GRADE_OTHERS, msg);

                await notificationRepository.AddAsync(notification, cancellationToken);
            }
        }

        private async Task<IEnumerable<UserGuid>> GetCuratorsWhoDidNotGradeStudentsAsync(ProjectInstance projectInstance, IterationId iterationId, CancellationToken cancellationToken)
        {
            var userIds = new List<UserGuid>();

            var gradesFromCuratorToStudent = await convertScoresService.GetScoresFromCuratorToStudentAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

            if (gradesFromCuratorToStudent.TryGetValue(iterationId, out var iterationGradesFromCuratorToStudent))
            {
                if (projectInstance.ThematicGroups.Main.CuratorId is not null)
                {
                    var isAllStudentsGraded = projectInstance.ThematicGroups.Main.Students.All(student => iterationGradesFromCuratorToStudent.ContainsKey(student.StudentId));

                    if (isAllStudentsGraded is false)
                    {
                        userIds.Add(projectInstance.ThematicGroups.Main.CuratorId);
                    }
                }

                foreach (var tGroup in projectInstance.ThematicGroups.Additional)
                {
                    if (tGroup.CuratorId is not null)
                    {
                        var isAllStudentsGraded = tGroup.Students.All(student => iterationGradesFromCuratorToStudent.ContainsKey(student.StudentId));

                        if (isAllStudentsGraded is false)
                        {
                            userIds.Add(tGroup.CuratorId);
                        }
                    }
                }
            }
            else
            {
                if (projectInstance.ThematicGroups.Main.CuratorId is not null)
                {
                    userIds.Add(projectInstance.ThematicGroups.Main.CuratorId);
                }
                foreach (var tGroup in projectInstance.ThematicGroups.Additional)
                {
                    if (tGroup.CuratorId is not null)
                    {
                        userIds.Add(tGroup.CuratorId);
                    }
                }
            }

            return userIds;
        }

        private async Task<IEnumerable<UserGuid>> GetStudentsWhoDidNotGradeStudentsAsync(ProjectInstance projectInstance, IterationId iterationId, CancellationToken cancellationToken)
        {
            var userIds = new List<UserGuid>();

            var students = projectInstance.GetParticipants();

            var gradesFromStudentToStudent = await convertScoresService.GetScoresFromStudentToStudentAsync(projectInstance.Iterations.Select(x => x.Id), projectInstance.GetUserToStudentMapping(), cancellationToken);

            if (gradesFromStudentToStudent.TryGetValue(iterationId, out var iterationGradesFromStudentToStudent))
            {
                foreach (var senderStudent in students)
                {
                    if (iterationGradesFromStudentToStudent.TryGetValue(senderStudent.StudentId, out var iterationGradesFromConcreteStudent))
                    {
                        var isAllStudentsGraded = students
                            .Where(receiverStudent => senderStudent.StudentId != receiverStudent.StudentId)
                            .All(receiverStudent => iterationGradesFromConcreteStudent.ContainsKey(receiverStudent.StudentId));

                        if (isAllStudentsGraded is false)
                        {
                            userIds.Add(senderStudent.UserGuid);
                        }
                    }
                    else
                    {
                        userIds.Add(senderStudent.UserGuid);
                    }
                }
            }
            else
            {
                foreach (var student in students)
                {
                    userIds.Add(student.UserGuid);
                }
            }

            return userIds;
        }
    }
}
