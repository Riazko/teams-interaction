using TeamProject.Modules.Teachers.Contract.Models;

namespace TeamProject.Modules.Teachers.Contract
{
    public interface ITeacherGrain : IGrainWithStringKey
    {
        /// <summary>
        /// Получить сведения о преподавателе
        /// </summary>
        public Task<Teacher> GetAsync(CancellationToken cancellationToken = default);
    }
}
