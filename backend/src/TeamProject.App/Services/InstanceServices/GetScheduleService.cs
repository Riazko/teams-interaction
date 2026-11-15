using TeamProject.App.DTO.Outgoing.Schedule;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Integrations.Schedule.Contract;
using TeamProject.Integrations.Schedule.Contract.Models;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetScheduleService(ICoreDbContext dbContext, IScheduleService scheduleService)
    {
        public async Task<Result<ScheduleDTO>> GetScheduleAsync(IAuthenticatedUser user, InstanceId instanceId, DateOnly date, IEnumerable<UserGuid> userIds, CancellationToken cancellationToken)
        {
            var instance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (instance is null)
            {
                return Result<ScheduleDTO>.Failure("Экземпляр проекта не найден");
            }

            if (!instance.HasPermissionToView(user))
            {
                return Result<ScheduleDTO>.Failure("Вы не можете просматривать данные этого проекта");
            }

            var teachers = new List<TeacherItem>();
            var students = new List<StudentItem>();

            if (instance.ThematicGroups.Main.CuratorId is not null && userIds.Contains(instance.ThematicGroups.Main.CuratorId))
            {
                var curator = await instance.ThematicGroups.Main.GetCuratorAsync(cancellationToken);

                if (curator.TeacherKey is not null)
                {
                    teachers.Add(new TeacherItem(curator.TeacherKey, curator.FullName));
                }
            }

            foreach (var tGroup in instance.ThematicGroups.Additional)
            {
                if (tGroup.CuratorId is not null && userIds.Contains(tGroup.CuratorId))
                {
                    var curator = await tGroup.GetCuratorAsync(cancellationToken);

                    if (curator.TeacherKey is not null)
                    {
                        teachers.Add(new TeacherItem(curator.TeacherKey, curator.FullName));
                    }
                }
            }

            foreach (var student in instance.GetParticipants().Where(student => userIds.Contains(student.UserGuid)))
            {
                var person = await student.GetPersonAsync(cancellationToken);

                students.Add(new StudentItem(student.StudentId, person.FullName, person.Guid));
            }

            var teacherEvents = await LoadTeacherEventsAsync(teachers.Select(x => x.Id), date, cancellationToken);
            var studentEvents = await LoadStudentEventsAsync(students.Select(x => x.Id), date, cancellationToken);

            var curatorsDTO = MapCurators(teachers, teacherEvents);
            var studentsDTO = MapStudents(students, studentEvents);

            return Result.Success(new ScheduleDTO(curatorsDTO, studentsDTO));
        }

        private record TeacherItem(TeacherKey Id, string FullName);
        private record StudentItem(StudentId Id, string FullName, UserGuid UserId);

        private static IEnumerable<ScheduleCuratorDTO> MapCurators(IEnumerable<TeacherItem> teachers, Dictionary<TeacherKey, IEnumerable<ITeacherScheduleEvent>> teachersEvents)
        {
            foreach (var teacher in teachers)
            {
                var events = teachersEvents[teacher.Id];
                var dtoEvents = events.Select(@event => new ScheduleEventDTO(@event.Discipline, @event.Date, new TimeRange(@event.BeginTime, @event.EndTime)));

                yield return new ScheduleCuratorDTO(teacher.Id, teacher.FullName, dtoEvents);
            }
        }

        private static IEnumerable<ScheduleStudentDTO> MapStudents(IEnumerable<StudentItem> students, Dictionary<StudentId, IEnumerable<IStudentScheduleEvent>> studentsEvents)
        {
            foreach (var student in students)
            {
                var studentId = student.Id;
                var userId = student.UserId;
                var events = studentsEvents[studentId];
                var dtoEvents = events.Select(@event => new ScheduleEventDTO(@event.Discipline, @event.Date, new TimeRange(@event.BeginTime, @event.EndTime)));

                yield return new ScheduleStudentDTO(studentId, student.FullName, dtoEvents);
            }
        }

        private async Task<Dictionary<StudentId, IEnumerable<IStudentScheduleEvent>>> LoadStudentEventsAsync(IEnumerable<StudentId> studentIds, DateOnly date, CancellationToken cancellationToken)
        {
            var tasks = new List<Task<KeyValuePair<StudentId, IEnumerable<IStudentScheduleEvent>>>>();

            foreach (var studentId in studentIds)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var events = await scheduleService.GetStudentEventsAsync(studentId.Value, date, cancellationToken);
                    return new KeyValuePair<StudentId, IEnumerable<IStudentScheduleEvent>>(studentId, events);
                }, cancellationToken));
            }

            var x = await Task.WhenAll(tasks);

            return x.ToDictionary();
        }

        private async Task<Dictionary<TeacherKey, IEnumerable<ITeacherScheduleEvent>>> LoadTeacherEventsAsync(IEnumerable<TeacherKey> teacherKeys, DateOnly date, CancellationToken cancellationToken)
        {
            var tasks = new List<Task<KeyValuePair<TeacherKey, IEnumerable<ITeacherScheduleEvent>>>>();

            foreach (var teacherKey in teacherKeys)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var events = await scheduleService.GetTeacherEventsAsync(teacherKey.Value, date, cancellationToken);
                    return new KeyValuePair<TeacherKey, IEnumerable<ITeacherScheduleEvent>>(teacherKey, events);
                }, cancellationToken));
            }

            var x = await Task.WhenAll(tasks);

            return x.ToDictionary();
        }
    }
}
