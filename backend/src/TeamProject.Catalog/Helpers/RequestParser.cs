using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Domain.ValueObjects.EduProgram;

namespace TeamProject.Catalog.Helpers
{
    internal static class RequestParser
    {
        public static ProjectInstanceStatusFilter ParseStatus(string? value)
        {
            return value switch
            {
                "active" => ProjectInstanceStatusFilter.Active,
                "closed" => ProjectInstanceStatusFilter.Closed,
                _ => ProjectInstanceStatusFilter.NotSet,
            };
        }

        public static NumberOfIterationsFilter ParseNumberOfIterations(string? value)
        {
            NumberOfIterationsFilter result = 0;

            if (!string.IsNullOrEmpty(value))
            {
                foreach (var numberOfIterationsPart in value.Split(','))
                {
                    var x = numberOfIterationsPart switch
                    {
                        "0" => NumberOfIterationsFilter.Zero,
                        "1" => NumberOfIterationsFilter.One,
                        "2" => NumberOfIterationsFilter.Two,
                        "3-and-more" => NumberOfIterationsFilter.ThreeAndMore,
                        _ => throw new ArgumentException("Invalid filter value"),
                    };

                    result |= x;
                }
            }
            return result;
        }

        public static NumberOfStudentsFilter ParseNumberOfStudents(string? value)
        {
            NumberOfStudentsFilter result = 0;

            if (!string.IsNullOrEmpty(value))
            {
                foreach (var numberOfStudentsPart in value.Split(','))
                {
                    var x = numberOfStudentsPart switch
                    {
                        "1" => NumberOfStudentsFilter.One,
                        "2" => NumberOfStudentsFilter.Two,
                        "3-7" => NumberOfStudentsFilter.ThreeToSeven,
                        "8-and-more" => NumberOfStudentsFilter.EightAndMore,
                        _ => throw new ArgumentException("Invalid filter value"),
                    };

                    result |= x;
                }
            }
            return result;
        }

        public static IEnumerable<ProgramId> ParseProgramIds(string? value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                foreach (var programId in value.Split(",").Select(int.Parse))
                {
                    yield return new ProgramId(programId);
                }
            }
        }

        public static bool ParseBooleanFilter(string? value) => !string.IsNullOrWhiteSpace(value);
    }
}
