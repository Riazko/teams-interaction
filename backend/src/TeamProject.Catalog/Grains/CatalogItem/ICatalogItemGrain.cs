using TeamProject.Catalog.Contract.Models;

namespace TeamProject.Catalog.Grains.CatalogItem
{
    /// <summary>
    /// Элемент каталога проектов
    /// </summary>
    /// <remarks>
    /// Идентификатор соответствует идентификатору экземпляра проекта
    /// </remarks>
    public interface ICatalogItemGrain : IGrainWithGuidKey
    {
        /// <summary>
        /// Полное обновление элемента каталога
        /// </summary>
        Task IndexAsync(CatalogItemDTO catalogItem, CancellationToken cancellationToken = default);

        /// <summary>
        /// Установить статус проекта
        /// </summary>
        /// <param name="isActive">Статус проекта:
        /// <list type="table">
        /// <item><term>true</term><description>Активный</description></item>
        /// <item><term>false</term><description>Завершенный</description></item>
        /// </list>
        /// </param>
        Task SetIsActiveAsync(bool isActive, CancellationToken cancellationToken = default);

        Task SetProjectTitleAsync(string projectTitle, CancellationToken cancellationToken = default);
    }
}
