using TeamProject.Showcase.Contract.Models;

namespace TeamProject.Showcase.Contract
{
    /// <summary>
    /// API модуля "Витрина проектов"
    /// </summary>
    public interface IShowcaseModuleAPI
    {
        /// <summary>
        /// Создать новую визитку на витрине проектов
        /// </summary>
        public Task UpdateShowcaseItemAsync(ShowcaseSite source, CancellationToken cancellationToken = default);
    }
}
