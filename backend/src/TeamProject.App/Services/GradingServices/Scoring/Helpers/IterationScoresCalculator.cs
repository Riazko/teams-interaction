using TeamProject.Core.Domain.Models;
using TeamProject.Domain.ValueObjects;
using TeamProject.Domain.ValueObjects.Iteration;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.Services.GradingServices.Scoring.Helpers
{
    /// <summary>
    /// Сервис для вычисления итогов по итерациям для заданных студентов
    /// </summary>
    public static class IterationScoresCalculator
    {
        /// <summary>
        /// Вычислить итоговые оценки студентов в итерациях
        /// </summary>
        /// <param name="iterationIds">Идентификаторы итераций, по которым будет вычисляться итоговая оценка</param>
        /// <param name="studentIds">Набор студентов, в котором будет проверяться взаимооценивание</param>
        /// <param name="scoresFromCuratorToStudent">Оценки от куратора</param>
        /// <param name="scoresFromStudentToStudent">Оценки от студентов</param>
        /// <param name="scoreWeight">Веса частей оценок от куратора и от студентов</param>
        public static IDictionary<IterationId, IDictionary<StudentId, StudentIterationResult>> CalculateIterationScores(
            IEnumerable<IterationId> iterationIds,
            IEnumerable<StudentId> studentIds,
            IDictionary<IterationId, IDictionary<StudentId, short>> scoresFromCuratorToStudent,
            IDictionary<IterationId, IDictionary<StudentId, IDictionary<StudentId, short>>> scoresFromStudentToStudent,
            ScoreWeight scoreWeight)
        {
            var iterationResults = new Dictionary<IterationId, IDictionary<StudentId, StudentIterationResult>>();

            var numberOfStudents = studentIds.Count();

            foreach (var iterationId in iterationIds)
            {
                if (!scoresFromCuratorToStudent.TryGetValue(iterationId, out var iterationScoresFromCuratorToStudent))
                {
                    iterationScoresFromCuratorToStudent = new Dictionary<StudentId, short>();
                }
                if (!scoresFromStudentToStudent.TryGetValue(iterationId, out var iterationScoresFromStudentToStudent))
                {
                    iterationScoresFromStudentToStudent = new Dictionary<StudentId, IDictionary<StudentId, short>>();
                }

                iterationResults.Add(iterationId, new Dictionary<StudentId, StudentIterationResult>());

                foreach (var studentId in studentIds)
                {
                    var score = scoreWeight.FromCurator * GetScoreFromCuratorToStudent(iterationScoresFromCuratorToStudent, studentId);

                    var ignoreMutualScore = GetNumberOfScoresFromStudentToOtherStudents(studentIds, iterationScoresFromStudentToStudent, studentId) < numberOfStudents - 1;

                    if (!ignoreMutualScore)
                    {
                        score += scoreWeight.FromStudents * GetScoreFromStudentsToStudent(studentIds, iterationScoresFromStudentToStudent, studentId);
                    }

                    score = Math.Round(score, 2, MidpointRounding.AwayFromZero);

                    iterationResults[iterationId].Add(studentId, new StudentIterationResult(score, ignoreMutualScore));
                }
            }

            return iterationResults;
        }

        /// <summary>
        /// Получить количество студентов, которых оценил в итерации заданный студент
        /// </summary>
        /// <param name="studentsGroup">Все студенты, которых мог оценить заданный студент</param>
        /// <param name="scores">Все взаимные оценки в итерации</param>
        /// <param name="studentId">Заданный студент</param>
        private static int GetNumberOfScoresFromStudentToOtherStudents(IEnumerable<StudentId> studentsGroup, IDictionary<StudentId, IDictionary<StudentId, short>> scores, StudentId studentId)
        {
            var numOfScores = 0;

            if (scores.TryGetValue(studentId, out var scoresFromUser))
            {
                foreach (var uniqueStudentId in studentsGroup)
                {
                    if (uniqueStudentId != studentId && scoresFromUser.ContainsKey(uniqueStudentId))
                    {
                        numOfScores++;
                    }
                }
            }

            return numOfScores;
        }

        /// <summary>
        /// Получить оценку заданному студенту от куратора в итерации
        /// </summary>
        /// <param name="scores">Все оценки куратора в итерации</param>
        /// <param name="studentId">Студент</param>
        /// <returns></returns>
        private static short GetScoreFromCuratorToStudent(IDictionary<StudentId, short> scores, StudentId studentId)
        {
            scores.TryGetValue(studentId, out short scoreFromCurator);

            return scoreFromCurator;
        }

        /// <summary>
        /// Вычислить оценку заданному студенту от других студентов в итерации
        /// </summary>
        /// <param name="studentsGroup">Студенты, оценки которых будут учтены</param>
        /// <param name="scores">Все взаимные оценки в итерации</param>
        /// <param name="studentId">Студент, для которого вычисляется оценка</param>
        private static double GetScoreFromStudentsToStudent(IEnumerable<StudentId> studentsGroup, IDictionary<StudentId, IDictionary<StudentId, short>> scores, StudentId studentId)
        {
            double sumOfScores = 0; // Именно double! Иначе результат деления будет округлен до целого!
            var numOfScores = 0;

            foreach (var uniqueStudentId in studentsGroup)
            {
                if (uniqueStudentId != studentId)
                {
                    if (scores.TryGetValue(uniqueStudentId, out var scoresFromUser))
                    {
                        if (scoresFromUser.TryGetValue(studentId, out var score))
                        {
                            sumOfScores += score;
                            numOfScores++;
                        }
                    }
                }
            }

            return 0 < numOfScores ? sumOfScores / numOfScores : 0;
        }
    }
}
