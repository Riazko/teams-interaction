namespace TeamProject.Platform.DotEnvFile
{
    public static class DotEnvFileLoader
    {
        /// <summary>
        /// Попытаться найти файл .env в каталоге с проектом и загрузить данные оттуда в переменные окружения
        /// </summary>
        /// <remarks>Если файл не найден, ошибки не будет</remarks>
        /// <param name="fileName">Имя файла с переменными окружения. По-умолчанию используется имя .env</param>
        /// <exception cref="InvalidDotEnvFileException"></exception>
        public static void LoadDotEnvFile(string fileName = ".env")
        {
            // 🔹 Определяем путь к корню решения (где лежит .sln)
            var dir = new DirectoryInfo(AppContext.BaseDirectory);

            // Идём вверх, пока не найдём .sln или корень диска
            while (dir != null && 0 == dir.GetFiles("*.sln").Length)
            {
                dir = dir.Parent;
            }

            // Если .sln не найден — fallback в каталог запуска
            var rootPath = dir?.FullName ?? AppContext.BaseDirectory;

            var envPath = Path.Combine(rootPath, fileName);

            if (!File.Exists(envPath))
            {
                return;
            }

            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var line in File.ReadAllLines(envPath))
            {
                var trimmed = line.Trim();

                // Пропускаем пустые строки и комментарии
                if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#'))
                {
                    continue;
                }

                var parts = trimmed.Split('=', 2);

                if (parts.Length != 2)
                {
                    continue;
                }

                var key = parts[0].Trim();
                var value = parts[1].Trim();

                if (!seenKeys.Add(key))
                {
                    throw new InvalidDotEnvFileException($"Duplicate key '{key}' found in .env file.");
                }

                // Обработка кавычек
                if (value.StartsWith("\"") && value.EndsWith("\"") || value.StartsWith("'") && value.EndsWith("'"))
                {
                    value = value[1..^1];
                }

                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
