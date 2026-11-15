namespace TeamProject.Presentation.Scheduler.Services
{
    public interface IAutoApproveShowcaseService
    {
        /// <summary>
        /// Автоматически одобрить публикацию сайтов-визиток при отсутствии ответа от заказчика
        /// </summary>
        Task AutoApproveShowcases(CancellationToken cancellationToken = default);
    }
}
