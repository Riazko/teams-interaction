using System.Text.Json;

namespace TeamProject.App.Customization
{
    public class PropertyNameConverter
    {
        private const char DOT = '.';

        public static string ToCamelCase(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var parts = value.Split(DOT);
            var camelCaseParts = new string[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                camelCaseParts[i] = JsonNamingPolicy.CamelCase.ConvertName(parts[i]);
            }

            return string.Join(DOT, camelCaseParts);
        }
    }
}
