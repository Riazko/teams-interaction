namespace TeamProject.Infrastructure.Orleans.Storages.Postgres
{
    internal static class GrainTypeExtensions
    {
        /// <summary>
        /// Сгенерировать имя таблицы для заданных типа грейна и имени стейта
        /// </summary>
        public static string GetDbTableName(this GrainType grainType, string stateName)
        {
            var cleanGrainName = TrimEnd(grainType.Value.ToString().ToLowerInvariant(), "grain");
            var cleanStateName = stateName.ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(cleanGrainName))
            {
                throw new ArgumentException("Tablename grain part is empty");
            }

            if (string.IsNullOrWhiteSpace(cleanStateName))
            {
                throw new ArgumentException("Tablename state part is empty");
            }

            return $"orleans_{cleanGrainName}_{cleanStateName}";
        }

        /// <summary>
        /// Удаляет подстроку из строки, если строка заканчивается этой подстрокой<br/>
        /// Исли строка не заканчивается этой подстрокой, то возвращается без изменений<br/>
        /// <strong>Поиск</strong> подстроки производится <strong>без учета регистра</strong> символов<br/>
        /// Регистр символов итоговой строки <strong>не изменяется</strong><br/>
        /// <br/>
        /// <strong>примеры:</strong><br/>
        /// TrimEnd("UserGrain", "grain") => "User"<br/>
        /// TrimEnd("DefaultState", "state") => "Default"
        /// </summary>
        private static string TrimEnd(string value, string suffix)
        {
            return value.EndsWith(suffix, StringComparison.InvariantCultureIgnoreCase)
                ? value[..^suffix.Length]
                : value;
        }
    }
}
