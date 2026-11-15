using TeamProject.App.Repositories;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.App.Services.GradingServices
{
    /// <summary>
    /// Преобразователь оценок в итерации в удобный вид
    /// </summary>
    public class ConvertScoresService(
        IGradeC2SRepository scoreFromCuratorToStudentRepository,
        IGradeS2SRepository scoreFromStudentToStudentRepository,
        IGradeS2CRepository scoreFromStudentToCuratorRepository)
    {

        /// <summary>
        /// Преобразовать оценки студентам от куратора
        /// </summary>
        public async Task<IDictionary<IterationId, IDictionary<StudentId, short>>> GetScoresFromCuratorToStudentAsync(IEnumerable<IterationId> iterationIds, CancellationToken cancellationToken)
        {
            var scoresFromCuratorToStudent = await scoreFromCuratorToStudentRepository.GetByIterationIdAsync(iterationIds, cancellationToken);

            var result = new Dictionary<IterationId, IDictionary<StudentId, short>>();

            foreach (var score in scoresFromCuratorToStudent)
            {
                if (!result.ContainsKey(score.IterationId))
                {
                    result.Add(score.IterationId, new Dictionary<StudentId, short>());
                }

                result[score.IterationId][score.StudentId] = score.Score;
            }

            return result;
        }

        /// <summary>
        /// Преобразовать взаимные оценки студентов
        /// </summary>
        /// <param name="studentForUser">Соответствие между пользователями и студентами</param>
        /// <returns>Вложенные IDictionary следующей структуры: [ID итерации][ID оценивающего студента][ID оцениваемого студента] => оценка</returns>
        public async Task<IDictionary<IterationId, IDictionary<StudentId, IDictionary<StudentId, short>>>> GetScoresFromStudentToStudentAsync(IEnumerable<IterationId> iterationIds, IDictionary<UserGuid, StudentId> studentForUser, CancellationToken cancellationToken)
        {
            var scoresFromStudentToStudent = await scoreFromStudentToStudentRepository.GetByIterationIdAsync(iterationIds, cancellationToken);

            var result = new Dictionary<IterationId, IDictionary<StudentId, IDictionary<StudentId, short>>>();

            foreach (var score in scoresFromStudentToStudent)
            {
                if (!result.ContainsKey(score.IterationId))
                {
                    result.Add(score.IterationId, new Dictionary<StudentId, IDictionary<StudentId, short>>());
                }

                if (studentForUser.TryGetValue(score.CreatorId, out var fromStudentId))
                {
                    if (!result[score.IterationId].ContainsKey(fromStudentId))
                    {
                        result[score.IterationId].Add(fromStudentId, new Dictionary<StudentId, short>());
                    }

                    result[score.IterationId][fromStudentId][score.StudentId] = score.Score;
                }
            }

            return result;
        }

        /// <summary>
        /// Преобразовать взаимные оценки студентов
        /// </summary>
        /// <param name="studentForUser">Соответствие между пользователями и студентами</param>
        /// <returns>Вложенные IDictionary следующей структуры: [ID итерации][ID оценивающего студента][ID оцениваемого студента] => оценка</returns>
        public async Task<IDictionary<IterationId, IDictionary<StudentId, short>>> GetScoresFromStudentToCuratorAsync(IEnumerable<IterationId> iterationIds, IDictionary<UserGuid, StudentId> studentForUser, CancellationToken cancellationToken)
        {
            var scoresFromStudentToCurator = await scoreFromStudentToCuratorRepository.GetByIterationIdAsync(iterationIds, cancellationToken);

            var result = new Dictionary<IterationId, IDictionary<StudentId, short>>();

            foreach (var score in scoresFromStudentToCurator)
            {
                if (!result.ContainsKey(score.IterationId))
                {
                    result.Add(score.IterationId, new Dictionary<StudentId, short>());
                }

                if (studentForUser.TryGetValue(score.CreatorId, out var fromStudentId))
                {
                    result[score.IterationId].TryAdd(fromStudentId, score.Score);
                }
            }

            return result;
        }
    }
}
