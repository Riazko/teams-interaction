using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.DTO.Outgoing.Shared;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.Student;

namespace TeamProject.App.DTO.Outgoing.Grading
{
    /// <summary>
    /// Данные для страницы оценивания участников по заданной итерации
    /// </summary>
    public class IterationGradingDTO
    {
        /// <summary>
        /// Текущий пользователь является куратором?
        /// </summary>
        public bool IsCurator { get; set; }

        /// <summary>
        /// Сведения об итерации
        /// </summary>
        public IterationDTO Iteration { get; } = new();

        /// <summary>
        /// Оценка от куратора
        /// </summary>
        public GradeFromCuratorDTO? GradeFromCurator { get; private set; }

        public IterationGradingDTO SetScoreFromCurator(short score, string? comment)
        {
            GradeFromCurator = new GradeFromCuratorDTO(score, comment);
            return this;
        }

        /// <summary>
        /// Статистика взаимного оценивания (только для студентов)
        /// </summary>
        public MutualGradingInfoDTO? MutualGradingInfo { get; private set; } = null;

        /// <summary>
        /// Заполнить статистику взаимного оценивания (только для студентов)
        /// </summary>
        public IterationGradingDTO SetMutualGradingInfo(Action<MutualGradingInfoDTO> builder)
        {
            MutualGradingInfo = new();

            builder(MutualGradingInfo);

            return this;
        }

        /// <summary>
        /// Студенты и мои оценки для них
        /// </summary>
        public IEnumerable<ThematicGroupStudents> ThematicGroups { get; set; } = null!;

        /// <summary>
        /// Куратор и его оценка
        /// </summary>
        public CuratorGradingDTO? Curator { get; private set; } = null;

        /// <summary>
        /// Указать сведения о кураторе
        /// </summary>
        public IterationGradingDTO SetCurator(PersonDTO person)
        {
            Curator = new CuratorGradingDTO(person);

            return this;
        }

        /// <summary>
        /// Установить для куратора оценку и комментарий к ней
        /// </summary>
        public IterationGradingDTO SetScoreToCurator(short? score, string? comment)
        {
            Curator?.SetGrade(score, comment);

            return this;
        }

        private readonly List<string> comments = new();

        /// <summary>
        /// Комментарии от других участников
        /// </summary>
        public IEnumerable<string> Comments
        {
            get
            {
                var random = new Random();

                return comments.OrderBy(x => random.Next());
            }
        }

        /// <summary>
        /// Добавить комментарий от другого участника
        /// </summary>
        public IterationGradingDTO AddComment(string comment)
        {
            comments.Add(comment);

            return this;
        }

        /// <summary>
        /// Сведения об итерации
        /// </summary>
        public class IterationDTO
        {
            /// <summary>
            /// Можно оценивать участников?
            /// </summary>
            public bool IsGradingOpened { get; private set; }

            /// <summary>
            /// Период дат для оценивания участников
            /// </summary>
            public DateRangeDTO? GradingPeriod { get; private set; }

            public IterationDTO SetIsGradingOpened(bool value)
            {
                IsGradingOpened = value;
                return this;
            }

            public IterationDTO SetGradingPeriod(DateRangeDTO? value)
            {
                GradingPeriod = value;
                return this;
            }
        }

        /// <summary>
        /// Статистика взаимного оценивания
        /// </summary>
        public class MutualGradingInfoDTO
        {
            /// <summary>
            /// Количество оценок от меня другим участникам
            /// </summary>
            public int NumberOfGradesFromMeToOthers { get; private set; }

            /// <summary>
            /// Количество оценок от других участников мне
            /// </summary>
            public int NumberOfGradesFromOthersToMe { get; private set; }

            /// <summary>
            /// Задать количество оценок от меня другим участникам
            /// </summary>
            public MutualGradingInfoDTO SetNumberOfGradesFromMeToOthers(int numberOfGrades)
            {
                NumberOfGradesFromMeToOthers = numberOfGrades;
                return this;
            }

            /// <summary>
            /// Задать количество оценок от других участников мне
            /// </summary>
            public MutualGradingInfoDTO SetNumberOfGradesFromOthersToMe(int numberOfGrades)
            {
                NumberOfGradesFromOthersToMe = numberOfGrades;
                return this;
            }
        }

        /// <summary>
        /// Оценка от куратора
        /// </summary>
        public class GradeFromCuratorDTO
        {
            public GradeFromCuratorDTO(short score, string? comment)
            {
                Score = score;
                Comment = comment;
            }

            public short Score { get; }

            public string? Comment { get; }
        }

        public class ThematicGroupStudents
        {
            public ThematicGroupStudents(ThematicGroupId id, string programTitle, IEnumerable<StudentGradingDTO> students)
            {
                Id = id;
                ProgramTitle = programTitle;
                Students = students;
            }

            public ThematicGroupId Id { get; }

            public string ProgramTitle { get; }

            public IEnumerable<StudentGradingDTO> Students { get; }
        }

        /// <summary>
        /// Информация о студенте и его оценке
        /// </summary>
        public class StudentGradingDTO
        {
            public StudentGradingDTO(StudentId studentId, PersonDTO person, string? role)
            {
                StudentId = studentId;
                Person = person;
                Role = role;
            }

            /// <summary>
            /// Идентификатор студента
            /// </summary>
            public StudentId StudentId { get; }

            /// <summary>
            /// Сведения о персоне
            /// </summary>
            public PersonDTO Person { get; }

            /// <summary>
            /// Роль в проекте
            /// </summary>
            public string? Role { get; }

            /// <summary>
            /// Оценка
            /// </summary>
            public short? Score { get; set; }

            /// <summary>
            /// Комментарий к оценке
            /// </summary>
            public string? Comment { get; set; }
        }

        /// <summary>
        /// Информация о кураторе и его оценке
        /// </summary>
        public class CuratorGradingDTO
        {
            public CuratorGradingDTO(PersonDTO person)
            {
                Person = person;
            }

            /// <summary>
            /// Сведения о персоне
            /// </summary>
            public PersonDTO Person { get; }

            /// <summary>
            /// Оценка
            /// </summary>
            public short? Score { get; private set; }

            /// <summary>
            /// Комментарий к оценке
            /// </summary>
            public string? Comment { get; private set; }

            public CuratorGradingDTO SetGrade(short? score, string? comment)
            {
                Score = score;
                Comment = comment;

                return this;
            }
        }
    }
}
