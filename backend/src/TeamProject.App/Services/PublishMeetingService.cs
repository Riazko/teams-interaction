using TeamProject.App.Repositories;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Meeting;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Schedule.Contract;
using TeamProject.Integrations.Schedule.Contract.Models;
using TeamProject.Modules.Users.Contract;

namespace TeamProject.App.Services
{
    public class PublishMeetingService(
        IEventRepository eventRepository,
        ICoreDbContext dbContext,
        IScheduleService scheduleService,
        IUsersModule usersModule)
    {
        public async Task PublishMeetingAsync(MeetingId meetingId, bool isNew, CancellationToken cancellationToken)
        {
            var meeting = await eventRepository.GetByIdAsync(meetingId, cancellationToken);

            if (meeting is null) return;

            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(meeting.InstanceId, cancellationToken);

            if (projectInstance is null) return;

            IScheduleEventRequest scheduleEventRequest;

            var curator = await GetCuratorAsync(projectInstance, meeting, cancellationToken);
            var studentIds = GetStudentIds(projectInstance, meeting).Select(x => x.Value);

            if (isNew)
            {
                scheduleEventRequest = new CreateScheduleEventRequest(meeting.Id.ToString(), meeting.Title, meeting.Date, meeting.TimeRange.Beginning, meeting.TimeRange.Ending, curator, studentIds)
                {
                    Description = meeting.Description,
                    Placement = meeting.Location,
                    ProjectTitle = projectInstance.Project.Title,
                };
            }
            else
            {
                scheduleEventRequest = new ChangeScheduleEventRequest(meeting.Id.ToString(), meeting.Title, meeting.Date, meeting.TimeRange.Beginning, meeting.TimeRange.Ending, curator, studentIds)
                {
                    Description = meeting.Description,
                    Placement = meeting.Location,
                    ProjectTitle = projectInstance.Project.Title,
                };
            }

            await scheduleService.PublishAsync(scheduleEventRequest, cancellationToken);
        }

        /// <summary>
        /// Получить идентификаторы студентов, участвующих во встрече
        /// </summary>
        private static IEnumerable<StudentId> GetStudentIds(ProjectInstance instance, CalendarEvent meeting)
        {
            var studentIds = instance
                .GetParticipants()
                .Where(student => meeting.ParticipantIds.Contains(student.UserGuid))
                .Select(student => student.StudentId);

            return studentIds;
        }

        /// <summary>
        /// Получить сведения о кураторе, если он является участником встречи
        /// </summary>
        private async Task<ScheduleEventCurator?> GetCuratorAsync(ProjectInstance instance, CalendarEvent meeting, CancellationToken cancellationToken)
        {
            UserGuid? curatorUserId = null;

            // если встречу создал куратор (любой), то в расписании отображаем именно его
            if (instance.IsUserACurator(meeting.CreatorId))
            {
                curatorUserId = meeting.CreatorId;
            }

            // если главный/единственный куратор есть в числе участников, в расписании отображаем его
            if (curatorUserId is null)
            {
                foreach (var userId in meeting.ParticipantIds)
                {
                    if (instance.IsUserTheMainCurator(userId))
                    {
                        curatorUserId = userId;
                        break;
                    }
                }
            }

            // если дополнительный куратор есть в числе участников, в расписании отображаем его
            if (curatorUserId is null)
            {
                foreach (var userId in meeting.ParticipantIds)
                {
                    if (instance.IsUserACurator(userId))
                    {
                        curatorUserId = userId;
                        break;
                    }
                }
            }

            if (curatorUserId is not null)
            {
                var curatorUser = await usersModule.GetPersonByGuidAsync(curatorUserId, cancellationToken);

                if (curatorUser is not null && curatorUser.TeacherKey is not null)
                {
                    return new ScheduleEventCurator(curatorUser.TeacherKey.Value, curatorUser.FullName);
                }
            }

            return null;
        }
    }
}
