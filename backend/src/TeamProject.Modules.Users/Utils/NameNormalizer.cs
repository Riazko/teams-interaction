using System.Text.RegularExpressions;

namespace TeamProject.Modules.Users.Utils
{
    internal static partial class NameNormalizer
    {
        // Генератор кода сам напишет реализацию этого метода при сборке проекта
        [GeneratedRegex(@"\s+")]
        private static partial Regex MultipleSpacesRegex();

        /// <summary>
        /// Заменяет все повторяющиеся пробелы на один.
        /// </summary>
        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            return MultipleSpacesRegex().Replace(input, " ").Trim();
        }
    }
}
