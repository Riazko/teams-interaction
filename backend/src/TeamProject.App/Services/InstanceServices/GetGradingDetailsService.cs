using Ardalis.Result;
using TeamProject.App.DTO.Outgoing.GradingDetails;
using TeamProject.App.Services.GradingServices;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetGradingDetailsService(ICoreDbContext dbContext, ConvertScoresService convertScoresService)
    {
        public async Task<Result<GradingDetailsDTO>> GetGradingDetailsPageAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            var isCurator = projectInstance.IsUserACurator(user.Guid);

            var canView = user.IsReader || isCurator || projectInstance.IsUserAProgramHead(user.Guid);

            if (!canView)
            {
                return Result.Forbidden();
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            var userToStudentMapping = projectInstance.GetUserToStudentMapping();

            var c2s = await convertScoresService.GetScoresFromCuratorToStudentAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);
            var s2s = await convertScoresService.GetScoresFromStudentToStudentAsync(projectInstance.Iterations.Select(x => x.Id), userToStudentMapping, cancellationToken);
            var s2c = await convertScoresService.GetScoresFromStudentToCuratorAsync(projectInstance.Iterations.Select(x => x.Id), userToStudentMapping, cancellationToken);

            var dto = new GradingDetailsDTO()
            {
                ShowStudentToCuratorScores = !isCurator,
            };

            var students = await GetStudents(projectInstance, cancellationToken);

            foreach (var student in students)
            {
                dto.AddStudent(student.StudentId, student.PersonName);
            }

            foreach (var iteration in projectInstance.Iterations)
            {
                var curatorToStudentsScores = new List<short?>();

                foreach (var toStudent in students)
                {
                    curatorToStudentsScores.Add(GetIterationScoreFromCuratorToStudent(c2s, iteration.Id, toStudent.StudentId));
                }

                var studentsToStudentsScores = new List<List<short?>>();
                var studentsToCuratorScores = new List<short?>();

                foreach (var fromStudent in students)
                {
                    var studentToStudentsScores = new List<short?>();

                    foreach (var toStudent in students)
                    {
                        studentToStudentsScores.Add(GetIterationScoreFromStudentToStudent(s2s, iteration.Id, fromStudent.StudentId, toStudent.StudentId));
                    }

                    studentsToStudentsScores.Add(studentToStudentsScores);

                    studentsToCuratorScores.Add(GetIterationScoreFromStudentToCurator(s2c, iteration.Id, fromStudent.StudentId));
                }

                var scores = new GradingDetailsIterationScoresDTO(curatorToStudentsScores, studentsToStudentsScores, isCurator ? null : studentsToCuratorScores);

                var iterationGradingPeriod = projectInstance.GetGradingPeriodForIteration(iteration.Id);
                var lastIterationGradingPeriod = projectInstance.GetGradingPeriodForIteration(projectInstance.Iterations.Last().Id);
                var isEditable = user.IsAdmin && !projectInstance.Completed && iterationGradingPeriod.Ending < today && today < lastIterationGradingPeriod.Ending.AddDays(Iteration.DAYS_FOR_OVERRIDE_SCORES_BY_ADMIN);

                dto.AddIteration(iteration.Id, iteration.Title, isEditable, scores);
            }

            return Result.Success(dto);
        }

        private record StudentDTO(StudentId StudentId, UserGuid UserId, string PersonName);

        private static async Task<IEnumerable<StudentDTO>> GetStudents(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var mapStudentTasks = projectInstance
                .GetParticipants()
                .Select(async student =>
                {
                    var person = await student.GetPersonAsync(cancellationToken);

                    return new StudentDTO(student.StudentId, student.UserGuid, person.FullName);
                });

            var studentsDto = await Task.WhenAll(mapStudentTasks);

            return studentsDto.OrderBy(x => x.PersonName);
        }

        private static short? GetIterationScoreFromCuratorToStudent(IDictionary<IterationId, IDictionary<StudentId, short>> scores, IterationId iterationId, StudentId studentId)
        {
            short? score = null;

            if (scores.TryGetValue(iterationId, out var scores1))
            {
                if (scores1.TryGetValue(studentId, out var foundScore))
                {
                    score = foundScore;
                }
            }

            return score;
        }

        private static short? GetIterationScoreFromStudentToStudent(IDictionary<IterationId, IDictionary<StudentId, IDictionary<StudentId, short>>> scores, IterationId iterationId, StudentId fromStudentId, StudentId toStudentId)
        {
            short? score = null;

            if (scores.TryGetValue(iterationId, out var scores1))
            {
                if (scores1.TryGetValue(fromStudentId, out var scores2))
                {
                    if (scores2.TryGetValue(toStudentId, out var foundScore))
                    {
                        score = foundScore;
                    }
                }
            }

            return score;
        }

        private static short? GetIterationScoreFromStudentToCurator(IDictionary<IterationId, IDictionary<StudentId, short>> scores, IterationId iterationId, StudentId studentId)
        {
            short? score = null;

            if (scores.TryGetValue(iterationId, out var scores1))
            {
                if (scores1.TryGetValue(studentId, out var foundScore))
                {
                    score = foundScore;
                }
            }

            return score;
        }
    }
}
