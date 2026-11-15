using TeamProject.App.Services.GradingServices.Scoring.Helpers;
using TeamProject.App.Services.GradingServices.Scoring.Models;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.GradingServices
{
    public class CalculateProjectResultsService(ConvertScoresService convertScoresService)
    {
        public async Task<IDictionary<StudentId, StudentScores>> CalculateAsync(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var c2s = await convertScoresService.GetScoresFromCuratorToStudentAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);
            var s2s = await convertScoresService.GetScoresFromStudentToStudentAsync(projectInstance.Iterations.Select(x => x.Id), projectInstance.GetUserToStudentMapping(), cancellationToken);

            var iterationIds = projectInstance.Iterations.Select(x => x.Id);
            var students = projectInstance.GetParticipants();
            var eduPeriod = projectInstance.EduPeriod;

            var results = new Dictionary<StudentId, StudentScores>();

            if (eduPeriod.IsLegacyCalculation() && projectInstance.Kind != ProjectKind.CORE)
            {
                foreach (var subgroup in projectInstance.Subgroups)
                {
                    var subgroupStudentIds = students
                        .Where(student => student.SubgroupId == subgroup.Id)
                        .Select(x => x.StudentId);

                    var iterationResults = IterationScoresCalculator.CalculateIterationScores(iterationIds, subgroupStudentIds, c2s, s2s, eduPeriod.GetScoreWeight());

                    var totalScores = TotalScoresCalculator.CalculateTotalScores(iterationIds, subgroupStudentIds, iterationResults);

                    var finalScores = FinalScoresCalculator.Calculate(subgroupStudentIds, totalScores, subgroup.ExpertsScore ?? 0);

                    AddStudentFinalScores(iterationIds, results, iterationResults, finalScores);
                }
            }
            else
            {
                var expertsScore = eduPeriod.IsLegacyCalculation() && projectInstance.Kind == ProjectKind.CORE
                    ? projectInstance.Subgroups.Max(x => x.ExpertsScore)
                    : projectInstance.ExpertsScore;

                var studentIds = students.Select(x => x.StudentId);

                var iterationResults = IterationScoresCalculator.CalculateIterationScores(iterationIds, studentIds, c2s, s2s, eduPeriod.GetScoreWeight());

                var totalScores = TotalScoresCalculator.CalculateTotalScores(iterationIds, studentIds, iterationResults);

                if (projectInstance.ThematicGroups.Main.Students.Any())
                {
                    var tgroupStudentIds = projectInstance.ThematicGroups.Main.Students.Select(x => x.StudentId);

                    var finalScores = FinalScoresCalculator.Calculate(tgroupStudentIds, totalScores, expertsScore ?? 0);

                    AddStudentFinalScores(iterationIds, results, iterationResults, finalScores);
                }

                foreach (var tgroup in projectInstance.ThematicGroups.Additional)
                {
                    var tgroupStudentIds = tgroup.Students.Select(x => x.StudentId);

                    var finalScores = FinalScoresCalculator.Calculate(tgroupStudentIds, totalScores, expertsScore ?? 0);

                    AddStudentFinalScores(iterationIds, results, iterationResults, finalScores);
                }
            }

            return results;
        }

        private static void AddStudentFinalScores(
            IEnumerable<IterationId> iterationIds,
            IDictionary<StudentId, StudentScores> results,
            IDictionary<IterationId, IDictionary<StudentId, StudentIterationResult>> iterationResults,
            IDictionary<StudentId, StudentScores> partialResults)
        {
            foreach (var studentFinalScore in partialResults)
            {
                var studentId = studentFinalScore.Key;
                var studentScores = studentFinalScore.Value;

                foreach (var iterationId in iterationIds)
                {
                    if (iterationResults[iterationId].TryGetValue(studentId, out var studentIterationResult))
                    {
                        studentScores.IterationResults.TryAdd(iterationId, studentIterationResult);
                    }
                }

                results.TryAdd(studentId, studentFinalScore.Value);
            }
        }
    }
}
