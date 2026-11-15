using Ardalis.Result;
using TeamProject.App.DTO.Outgoing.GradingResult;
using TeamProject.App.Repositories;
using TeamProject.App.Services.GradingServices;
using TeamProject.App.Services.GradingServices.Scoring.Models;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetResultGradesPageService(
        ICoreDbContext dbContext,
        IInstanceStudentResultRepository instanceStudentResultRepository,
        ConvertScoresService convertScoresService,
        CalculateProjectResultsService calculateProjectResultsService,
        CalculateCuratorResultsService calculateCuratorResultsService)
    {
        public async Task<Result<GradingResultDTO>> GetResultGradesPageAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var showCuratorScores = user.IsReader || projectInstance.IsUserACurator(user.Guid) || projectInstance.IsUserAProgramHead(user.Guid);

            var results = await calculateProjectResultsService.CalculateAsync(projectInstance, cancellationToken);

            var curatorResults = await calculateCuratorResultsService.CalculateAsync(projectInstance, cancellationToken);

            var canCloseScoring = projectInstance.HasPermissionToCloseGrading(user) && !projectInstance.Completed && !projectInstance.IsIterationsCompleted() && await IsLastIterationScoredByCuratorAsync(projectInstance, cancellationToken);
            var canCompleteProject = projectInstance.HasPermissionToCompleteProject(user) && !projectInstance.Completed && projectInstance.HasExpertsScore() && projectInstance.HasProjectReport() && projectInstance.HasProjectPresentation();
            var canUncompleteProject = user.IsAdmin && projectInstance.Completed;
            var canSetExpertsScore = (user.IsAdmin || projectInstance.IsUserTheMainCurator(user.Guid)) && !projectInstance.Completed;
            var canDownloadProtocol = user.IsReader || projectInstance.IsUserACurator(user.Guid) || projectInstance.IsUserAProgramHead(user.Guid);

            var dtoStatus = new GradingResultStatusDTO()
            {
                CanCloseScoring = canCloseScoring,
                CanSetExpertsScore = canSetExpertsScore,
                CanDownloadProtocol = projectInstance.Completed && canDownloadProtocol,
                CanCompleteProject = canCompleteProject,
                CanUncompleteProject = canUncompleteProject,
                IsScoringClosed = projectInstance.GradingClosed,
                IsProjectCompleted = projectInstance.Completed,
                HasLegacyExpertsScores = projectInstance.EduPeriod.IsLegacyCalculation(),
            };

            var dtoIterations = GetIterationsDto(projectInstance);

            var dtoThematicGroups = await GetThematicGroupsDtoAsync(showCuratorScores, projectInstance, curatorResults, results, cancellationToken);

            var dto = new GradingResultDTO(dtoStatus, projectInstance.ExpertsScore, dtoIterations, dtoThematicGroups);

            return Result.Success(dto);
        }

        private static List<GradingResultIterationDTO> GetIterationsDto(ProjectInstance projectInstance)
        {
            var dtoIterations = new List<GradingResultIterationDTO>();

            foreach (var iteration in projectInstance.Iterations)
            {
                string? status;

                if (projectInstance.GradingClosed)
                {
                    status = "IN_PAST";
                }
                else
                {
                    var today = DateOnly.FromDateTime(DateTime.Now);

                    if (projectInstance.GetGradingPeriodForIteration(iteration.Id).IsAfter(today))
                    {
                        status = "IN_FUTURE";
                    }
                    else if (projectInstance.GetGradingPeriodForIteration(iteration.Id).IsBefore(today))
                    {
                        status = "IN_PAST";
                    }
                    else
                    {
                        status = "IN_PROGRESS";
                    }
                }

                dtoIterations.Add(new GradingResultIterationDTO(iteration.Id, status));
            }

            return dtoIterations;
        }

        private async Task<IEnumerable<GradingResultThematicGroup>> GetThematicGroupsDtoAsync(
            bool showCuratorScores,
            ProjectInstance projectInstance,
            IDictionary<ThematicGroupId, CuratorScores> curatorResults,
            IDictionary<StudentId, StudentScores> results,
            CancellationToken cancellationToken)
        {
            var storedResults = await instanceStudentResultRepository.GetByInstanceIdAsync(projectInstance.Id, cancellationToken);

            var mainThematicGroupCuratorResult = curatorResults[projectInstance.ThematicGroups.Main.Id];

            var mainTgDto = await GetThematicGroupDto(showCuratorScores, projectInstance, projectInstance.ThematicGroups.Main, mainThematicGroupCuratorResult, results, storedResults, cancellationToken);

            var dtoThematicGroups = new List<GradingResultThematicGroup>
            {
                mainTgDto,
            };

            foreach (var tgroup in projectInstance.ThematicGroups.Additional)
            {
                var curatorResult = curatorResults[tgroup.Id];

                var tgDto = await GetThematicGroupDto(showCuratorScores, projectInstance, tgroup, curatorResult, results, storedResults, cancellationToken);

                dtoThematicGroups.Add(tgDto);
            }

            return dtoThematicGroups;
        }

        private static async Task<GradingResultThematicGroup> GetThematicGroupDto(
            bool showCuratorScores,
            ProjectInstance projectInstance,
            ProjectInstance.ProjectInstanceThematicGroup thematicGroup,
            CuratorScores curatorScores,
            IDictionary<StudentId, StudentScores> results,
            IEnumerable<InstanceStudentResult> storedResults,
            CancellationToken cancellationToken = default)
        {
            GradingResultCuratorDTO? dtoCurator = null;

            if (showCuratorScores && thematicGroup.CuratorId is not null)
            {
                var curatorIterationResults = new List<double>();

                foreach (var iteration in projectInstance.Iterations)
                {
                    if (curatorScores.IterationResults.TryGetValue(iteration.Id, out var iterationResult))
                    {
                        curatorIterationResults.Add(iterationResult);
                    }
                }

                var curator = await thematicGroup.GetCuratorAsync(cancellationToken);

                dtoCurator = new GradingResultCuratorDTO(curator.FullName, curatorIterationResults, curatorScores.TotalScore, curatorScores.FinalScore);
            }

            var dtoStudents = new List<GradingResultStudentDTO>();

            foreach (var student in thematicGroup.Students)
            {
                var studentId = student.StudentId;

                if (results.TryGetValue(studentId, out var studentResults))
                {
                    var studentIterationResults = new List<StudentIterationResult>();

                    foreach (var iteration in projectInstance.Iterations)
                    {
                        if (studentResults.IterationResults.TryGetValue(iteration.Id, out var iterationResults))
                        {
                            studentIterationResults.Add(iterationResults);
                        }
                    }

                    var person = await student.GetPersonAsync(cancellationToken);

                    var dtoStudent = new GradingResultStudentDTO(
                        studentId,
                        person.FullName,
                        studentIterationResults,
                        studentResults.TotalScore,
                        studentResults.Coefficient,
                        studentResults.FinalScore);

                    var studentStoredResult = storedResults.SingleOrDefault(x => x.StudentId == student.StudentId);

                    if (studentStoredResult is not null)
                    {
                        if (studentStoredResult.FinalScore.HasValue)
                        {
                            dtoStudent.SetBrsScore(studentStoredResult.FinalScore.Value);
                        }

                        if (studentStoredResult.RetakedScore.HasValue)
                        {
                            dtoStudent.SetRetakedScore(studentStoredResult.RetakedScore.Value);
                        }
                    }

                    if (projectInstance.EduPeriod.IsLegacyCalculation())
                    {
                        var subgroupExpertsScore = projectInstance.GetExpertScoreForTheSubgroup(student.SubgroupId);

                        if (subgroupExpertsScore.HasValue)
                        {
                            dtoStudent.SetExpertsScore(subgroupExpertsScore.Value);
                        }
                    }

                    dtoStudents.Add(dtoStudent);
                }
            }

            return new GradingResultThematicGroup(thematicGroup.Id, thematicGroup.Program.Title, dtoCurator, dtoStudents.OrderBy(x => x.Fullname));
        }

        private async Task<bool> IsLastIterationScoredByCuratorAsync(ProjectInstance projectInstance, CancellationToken cancellationToken)
        {
            var lastIteration = projectInstance.Iterations.LastOrDefault();

            if (lastIteration is not null)
            {
                var scoresFromCuratorToStudent = await convertScoresService.GetScoresFromCuratorToStudentAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

                if (scoresFromCuratorToStudent.TryGetValue(lastIteration.Id, out var lastIterationScores))
                {
                    var studentIds = projectInstance.GetParticipants().Select(x => x.StudentId);

                    return studentIds.All(lastIterationScores.ContainsKey);
                }
            }

            return false;
        }
    }
}
