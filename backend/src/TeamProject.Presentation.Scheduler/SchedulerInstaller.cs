using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.AspNetCore;
using TeamProject.Presentation.Scheduler.Jobs;

namespace TeamProject.Presentation.Scheduler
{
    public static class SchedulerInstaller
    {
        public static IServiceCollection AddScheduler(this IServiceCollection services)
        {
            services.AddSingleton<ISchedulerService, SchedulerService>();

            services.AddQuartz(quartz =>
            {
                quartz.ScheduleJob<QuartzStartedJob>(trigger =>
                {
                    trigger.StartNow();
                });

                quartz.ScheduleJob<PublishDayChangedEventJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 0, minute: 0));
                });

                quartz.ScheduleJob<AutoApproveShowcaseJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 0, minute: 0));
                });

                quartz.ScheduleJob<PrepareNotificationsJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 0, minute: 0));
                });

                quartz.ScheduleJob<ImportEduProgramsJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 2, minute: 0));
                });

                quartz.ScheduleJob<UpdateCatalogJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 2, minute: 30));
                });

                quartz.ScheduleJob<NotifyProgramHeadsJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 10, minute: 0));
                });

                quartz.ScheduleJob<SendProjectProtectionInvitesJob>(trigger =>
                {
                    trigger.WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(hour: 17, minute: 0));
                });

                quartz.ScheduleJob<ProcessOutboxJob>(trigger =>
                {
                    trigger.WithSimpleSchedule(schedule =>
                    {
                        schedule.WithIntervalInMinutes(1);
                        schedule.RepeatForever();
                    });
                    trigger.StartNow();
                });
            });

            services.AddQuartzServer(options =>
            {
                // Дождаться выполнения задач при завершении работы приложения
                options.WaitForJobsToComplete = true;
            });

            return services;
        }
    }
}
