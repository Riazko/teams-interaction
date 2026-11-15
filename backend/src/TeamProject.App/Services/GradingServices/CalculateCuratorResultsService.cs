using TeamProject.App.Services.GradingServices.Scoring.Models;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.GradingServices
{
    public class CalculateCuratorResultsService(ConvertScoresService convertScoresService)
    {
        public async Task<IDictionary<ThematicGroupId, CuratorScores>> CalculateAsync(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var s2c = await convertScoresService.GetScoresFromStudentToCuratorAsync(projectInstance.Iterations.Select(x => x.Id), projectInstance.GetUserToStudentMapping(), cancellationToken);

            var iterationIds = projectInstance.Iterations.Select(x => x.Id);

            var results = new Dictionary<ThematicGroupId, CuratorScores>();

            var mainTGroupId = projectInstance.ThematicGroups.Main.Id;
            var mainTGroupStudentIds = projectInstance.ThematicGroups.Main.Students.Select(x => x.StudentId);

            results.Add(mainTGroupId, ProcessThematicGroup(iterationIds, mainTGroupStudentIds, s2c));

            foreach (var tgroup in projectInstance.ThematicGroups.Additional)
            {
                var tgroupStudentIds = tgroup.Students.Select(x => x.StudentId);

                results.Add(tgroup.Id, ProcessThematicGroup(iterationIds, tgroupStudentIds, s2c));
            }

            return results;
        }

        /// <summary>
        /// Рассчитать баллы куратору тематической группы (обезличенному, привязка к тематической группе, не к пользователю)
        /// </summary>
        private static CuratorScores ProcessThematicGroup(IEnumerable<IterationId> iterationIds, IEnumerable<StudentId> studentIds, IDictionary<IterationId, IDictionary<StudentId, short>> scores)
        {
            var result = new CuratorScores();

            double totalScore = 0;

            foreach (var iterationId in iterationIds)
            {
                double scoreSum = 0;
                int scoreNum = 0;

                foreach (var studentId in studentIds)
                {
                    if (scores.TryGetValue(iterationId, out var iterationScores))
                    {
                        if (iterationScores.TryGetValue(studentId, out var studentScore))
                        {
                            scoreNum++;
                            scoreSum += studentScore;
                        }
                    }
                }

                double scoreAvg = 0 < scoreNum ? Math.Round(scoreSum / scoreNum, 2, MidpointRounding.AwayFromZero) : 0;

                totalScore += scoreAvg;

                result.IterationResults.Add(iterationId, scoreAvg);
            }

            if (iterationIds.Any())
            {
                result.TotalScore = Math.Round(totalScore, 2, MidpointRounding.AwayFromZero);

                double totalAvg = totalScore / iterationIds.Count();

                result.FinalScore = (short)Math.Round(totalAvg, 0, MidpointRounding.AwayFromZero);
            }

            return result;
        }
    }
}
