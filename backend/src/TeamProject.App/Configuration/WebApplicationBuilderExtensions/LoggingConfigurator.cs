using NLog;
using NLog.Config;
using NLog.Targets;
using NLog.Web;
using LogLevel = NLog.LogLevel;

namespace TeamProject.App.Configuration.WebApplicationBuilderExtensions
{
    internal static class LoggingConfigurator
    {
        private const int MAX_LOG_FILE_SIZE_IN_BYTES = 10 * 1024 * 1024;

        private const string LOG_LAYOUT_FULL =
            "${longdate}|${level:uppercase=true}|${logger}|${message} ${onexception:${newline}EXCEPTION\\:${exception:format=ToString,Data:maxInnerExceptionLevel=5:innerFormat=ToString,Data}${newline}}";

        /// <summary>
        /// Настроить логирование в приложении
        /// </summary>
        public static WebApplicationBuilder ConfigureLogging(this WebApplicationBuilder builder)
        {
            var logPath = builder.Configuration.GetValue<string>("LOG_PATH") ?? throw new Exception("LOG_PATH is null");

            builder.Services.AddLogging(logging =>
            {
                logging.ClearProviders();
                //logging.AddConsole();
            });

            builder.Host.UseNLog();

            ConfigureNLog(logPath);

            return builder;
        }

        /// <summary>
        /// Настроить NLog
        /// </summary>
        private static void ConfigureNLog(string logPath)
        {
            if (string.IsNullOrWhiteSpace(logPath))
            {
                throw new ArgumentException("Log path is not set");
            }

            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }

            var nLogConfig = new LoggingConfiguration();

            // общий журнал приложения

            var fileTarget = new FileTarget()
            {
                FileName = Path.Combine(logPath, "app.log"),
                Layout = LOG_LAYOUT_FULL,
                ArchiveAboveSize = MAX_LOG_FILE_SIZE_IN_BYTES,
                ArchiveEvery = FileArchivePeriod.Day,
                ArchiveFileName = Path.Combine(logPath, "app_{###}.log"),
                ArchiveSuffixFormat = "_{#}",
                MaxArchiveFiles = 10,
            };

            nLogConfig.AddTarget("file", fileTarget);

            ConfigureLogSources(nLogConfig, fileTarget);

            // вывод в консоль всего подряд

            var consoleTarget = new ConsoleTarget()
            {
                Layout = LOG_LAYOUT_FULL,
            };

            nLogConfig.AddTarget("console", consoleTarget);

            ConfigureLogSources(nLogConfig, consoleTarget);

            LogManager.Configuration = nLogConfig;
        }

        private static void ConfigureLogSources(LoggingConfiguration loggingConfiguration, Target target)
        {
            loggingConfiguration.AddRule(new LoggingRule("EasyNetQ.*", target)
            {
                FinalMinLevel = LogLevel.Fatal,
            });

            loggingConfiguration.AddRule(new LoggingRule("Microsoft.*", target)
            {
                FinalMinLevel = LogLevel.Warn,
            });

            loggingConfiguration.AddRule(new LoggingRule("Microsoft.EntityFrameworkCore.*", target)
            {
                FinalMinLevel = LogLevel.Warn,
            });

            loggingConfiguration.AddRule(new LoggingRule("Microsoft.AspNetCore.DataProtection.*", target)
            {
                FinalMinLevel = LogLevel.Error,
            });

            loggingConfiguration.AddRule(new LoggingRule("Orleans.Runtime.SiloOptionsLogger", target)
            {
                FinalMinLevel = LogLevel.Warn,
            });

            loggingConfiguration.AddRule(new LoggingRule("Quartz.*", target)
            {
                FinalMinLevel = LogLevel.Warn,
            });

            loggingConfiguration.AddRule(new LoggingRule("System.Net.Http.HttpClient.*", target)
            {
                FinalMinLevel = LogLevel.Warn,
            });

            loggingConfiguration.AddRule(new LoggingRule("TeamProject.Infrastructure.Auth.BasicAuthentication", target)
            {
                FinalMinLevel = LogLevel.Error,
            });

            // все остальное
            // важно, чтобы правило было последним в списке
            loggingConfiguration.AddRule(new LoggingRule("*", LogLevel.Info, target));
        }
    }
}
