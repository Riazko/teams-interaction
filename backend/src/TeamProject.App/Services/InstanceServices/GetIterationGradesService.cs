using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using TeamProject.App.DTO.Outgoing.Grading;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.DTO.Outgoing.Shared;
using TeamProject.App.Infrastructure.DB.Data;
using TeamProject.Core.Domain.Auth;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Modules.Users.Contract;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetIterationGradesService(TeamProjectDbContext dbContext, IUsersModule usersModule)
    {
        public async Task<Result<IterationGradingDTO>> GetIterationGradesPageAsync(IAuthenticatedUser user, IterationId iterationId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIterationIdAsync(iterationId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            var iteration = projectInstance.Iterations.Single(x => x.Id == iterationId);

            var isCurator = projectInstance.IsUserACurator(user.Guid);
            var isStudent = projectInstance.IsUserAParticipant(user.Guid);

            var students = projectInstance.GetParticipants();
            var studentUserIds = students.Select(x => x.UserGuid);

            var iterationDates = projectInstance.GetGradingPeriodForIteration(iteration.Id);

            var isGradingPeriodOpened = !projectInstance.Completed && !projectInstance.GradingClosed && iterationDates.IsTodayInRange();

            var dto = new IterationGradingDTO()
            {
                IsCurator = isCurator,
            };

            dto.Iteration.SetIsGradingOpened(isGradingPeriodOpened);
            dto.Iteration.SetGradingPeriod(new DateRangeDTO(iterationDates.Beginning, iterationDates.Ending));

            var instanceStudentIds = students.Select(x => x.StudentId);

            if (isStudent)
            {
                var studentId = students.Single(x => x.UserGuid == user.Guid).StudentId;

                var gradeFromCurator = await dbContext.EstimationsFromCuratorToStudent
                    .Where(x => x.IterationId == iteration.Id)
                    .Where(x => x.StudentId == studentId)
                    .SingleOrDefaultAsync(cancellationToken);

                if (gradeFromCurator is not null)
                {
                    dto.SetScoreFromCurator(gradeFromCurator.Score, gradeFromCurator.Comment);
                }

                var numberOfScoresFromCurrentUserToOthers = await dbContext.EstimationsFromStudentToStudent
                    .Where(x => x.CreatorId == user.Guid)
                    .Where(x => x.IterationId == iteration.Id)
                    .Where(x => instanceStudentIds.Contains(x.StudentId))
                    .CountAsync(cancellationToken);

                var scoresFromOthersToCurrentUser = await dbContext.EstimationsFromStudentToStudent
                    .Where(x => x.IterationId == iteration.Id)
                    .Where(x => x.StudentId == studentId)
                    .Where(x => studentUserIds.Contains(x.CreatorId))
                    .ToArrayAsync(cancellationToken);

                var numberOfScoresFromOthersToCurrentUser = scoresFromOthersToCurrentUser.Length;

                foreach (var score in scoresFromOthersToCurrentUser)
                {
                    if (!string.IsNullOrEmpty(score.Comment))
                    {
                        dto.AddComment(score.Comment);
                    }
                }

                dto.SetMutualGradingInfo(mutualGradingInfo =>
                {
                    mutualGradingInfo.SetNumberOfGradesFromMeToOthers(numberOfScoresFromCurrentUserToOthers);
                    mutualGradingInfo.SetNumberOfGradesFromOthersToMe(numberOfScoresFromOthersToCurrentUser);
                });

                var curatorUserId = projectInstance.GetCuratorOfStudent(studentId);

                if (curatorUserId is not null)
                {
                    var curatorUser = await usersModule.GetPersonByGuidAsync(curatorUserId, cancellationToken);

                    var s2c = await dbContext.EstimationsFromStudentToCurator
                        .Where(x => x.CreatorId == user.Guid)
                        .Where(x => x.IterationId == iteration.Id)
                        .SingleOrDefaultAsync(cancellationToken);

                    dto.SetCurator(new PersonDTO(curatorUserId, curatorUser!.FullName, curatorUser!.AvatarUrl?.ToString()));

                    if (s2c is not null)
                    {
                        dto.SetScoreToCurator(s2c.Score, s2c.Comment);
                    }
                }

                var s2s = await dbContext.EstimationsFromStudentToStudent
                    .AsNoTracking()
                    .Where(x => x.CreatorId == user.Guid)
                    .Where(x => x.IterationId == iteration.Id)
                    .ToArrayAsync(cancellationToken);

                var thematicGroupStudents = new List<IterationGradingDTO.ThematicGroupStudents>();

                var mapMainStudentTasks = projectInstance.ThematicGroups.Main.Students
                    .Where(student => student.UserGuid != user.Guid)
                    .Select(async student =>
                    {
                        var person = await student.GetPersonAsync(cancellationToken);

                        var personDto = new PersonDTO(user.Guid, person.FullName, person.AvatarUrl?.ToString());

                        var grade = s2s.SingleOrDefault(grade => grade.StudentId == student.StudentId);

                        return new IterationGradingDTO.StudentGradingDTO(student.StudentId, personDto, student.Role)
                        {
                            Score = grade?.Score,
                            Comment = grade?.Comment,
                        };
                    });

                var dtoMainStudents = (await Task.WhenAll(mapMainStudentTasks)).OrderBy(x => x.Person.Fullname);

                var mainThematicGroupStudents = new IterationGradingDTO.ThematicGroupStudents(projectInstance.ThematicGroups.Main.Id, projectInstance.ThematicGroups.Main.Program.Title, dtoMainStudents);

                thematicGroupStudents.Add(mainThematicGroupStudents);

                foreach (var tGroup in projectInstance.ThematicGroups.Additional)
                {
                    var mapStudentTasks = tGroup.Students
                        .Where(student => student.UserGuid != user.Guid)
                        .Select(async student =>
                        {
                            var user = await student.GetPersonAsync(cancellationToken);

                            var person = new PersonDTO(user.Guid, user.FullName, user.AvatarUrl?.ToString());
                            var grade = s2s.SingleOrDefault(grade => grade.StudentId == student.StudentId);

                            return new IterationGradingDTO.StudentGradingDTO(student.StudentId, person, student.Role)
                            {
                                Score = grade?.Score,
                                Comment = grade?.Comment,
                            };
                        });

                    var dtoStudents = (await Task.WhenAll(mapStudentTasks)).OrderBy(x => x.Person.Fullname);

                    thematicGroupStudents.Add(new IterationGradingDTO.ThematicGroupStudents(tGroup.Id, tGroup.Program.Title, dtoStudents));
                }

                dto.ThematicGroups = thematicGroupStudents;
            }

            if (isCurator)
            {
                var curatorStudents = projectInstance.GetStudentsForCurator(user.Guid);

                var c2s = await dbContext.EstimationsFromCuratorToStudent
                    .AsNoTracking()
                    .Where(x => x.IterationId == iteration.Id)
                    .ToArrayAsync(cancellationToken);

                var mapStudentTasks = curatorStudents
                    .Select(async student =>
                    {
                        var user = await student.GetPersonAsync(cancellationToken);

                        var person = new PersonDTO(user.Guid, user.FullName, user.AvatarUrl?.ToString());
                        var grade = c2s.SingleOrDefault(grade => grade.StudentId == student.StudentId);

                        return new IterationGradingDTO.StudentGradingDTO(student.StudentId, person, student.Role)
                        {
                            Score = grade?.Score,
                            Comment = grade?.Comment,
                        };
                    });

                var dtoStudents = (await Task.WhenAll(mapStudentTasks)).OrderBy(x => x.Person.Fullname);

                dto.ThematicGroups =
                [
                    new IterationGradingDTO.ThematicGroupStudents(projectInstance.ThematicGroups.Main.Id, projectInstance.ThematicGroups.Main.Program.Title, dtoStudents)
                ];
            }

            return Result.Success(dto);
        }
    }
}
