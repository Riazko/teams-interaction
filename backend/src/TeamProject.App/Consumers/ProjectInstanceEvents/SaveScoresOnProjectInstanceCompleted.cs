using TeamProject.App.Repositories;
using TeamProject.App.Services.GradingServices;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Integrations.ServiceBus.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Consumers.ProjectInstanceEvents
{
    public class SaveScoresOnProjectInstanceCompleted(
        ICoreDbContext dbContext,
        IInstanceStudentResultRepository instanceStudentResultRepository,
        CalculateProjectResultsService calculateProjectResultsService,
        IServiceBusClient serviceBusClient) : IEventHandler<ProjectInstanceCompleted>
    {
        public async Task HandleAsync(ProjectInstanceCompleted message, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(message.InstanceId, cancellationToken);

            if (projectInstance is null)
            {
                return;
            }

            // Убрано 2025-12-12
            // Причина - перестали сохраняться вообще все оценки, так как обработчик вызывается уже после закрытия проекта и флаг всегда true
            // TODO: надо придумать альтернативу, для защиты итоговых оценок от пересчита
            //if (projectInstance.StudentsLocked)
            //{
            //    return;
            //}

            var results = await calculateProjectResultsService.CalculateAsync(projectInstance, cancellationToken);

            foreach (var result in results)
            {
                var studentId = result.Key;
                var finalScore = result.Value.FinalScore;
                var coefficient = result.Value.Coefficient;

                await SaveOneResult(projectInstance.Id, studentId, finalScore, coefficient, cancellationToken);
            }
        }

        private async Task SaveOneResult(InstanceId instanceId, StudentId studentId, short finalScore, float coefficient, CancellationToken cancellationToken)
        {
            var dbResult = await instanceStudentResultRepository.GetByIdAsync(instanceId, studentId, cancellationToken);

            if (dbResult is null)
            {
                dbResult = new InstanceStudentResult(instanceId, studentId, finalScore, coefficient);

                await instanceStudentResultRepository.CreateAsync(dbResult, cancellationToken);
            }
            else
            {
                dbResult.SetFinalScore(finalScore, coefficient);

                await instanceStudentResultRepository.UpdateAsync(dbResult, cancellationToken);
            }

            await serviceBusClient.CreateCertificateForStudentAsync(studentId, cancellationToken);
        }
    }
}
