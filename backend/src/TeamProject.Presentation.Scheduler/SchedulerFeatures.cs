using TeamProject.Platform.FeatureFlags;

namespace TeamProject.Presentation.Scheduler
{
    public static class SchedulerFeatures
    {
        public readonly static FeatureDescriptor CatalogUpdating = new("catalog-updating", "Принудительное периодическое обновление каталога проектов");

        public readonly static FeatureDescriptor ImportEduPrograms = new("import-edu-programs", "Импорт образовательных программ из УПОП");

        public readonly static FeatureDescriptor Outbox = new("outbox", "Обслуживание Transactional Outbox");

        public readonly static FeatureDescriptor ProcessCustomerUsers = new("process-customer-users", "Создание пользователей для заказчиков проектов");

        public readonly static FeatureDescriptor ProgramHeadNotifications = new("rop-notifу", "Рассылка уведомлений РОПам");

        public readonly static FeatureDescriptor ProtectionInvitations = new("protection-invitations", "Рассылка приглашений на защиту проекта");

        public readonly static FeatureDescriptor RunDailyTasks = new("run-daily-tasks", "Запуск ежедневных задач");

        public readonly static FeatureDescriptor SendNotifications = new("send-notifications", "Рассылка уведомлений в бот");

        public readonly static FeatureDescriptor ServiceBusReceiver = new("lk-connect-receiver", "Получение данных из lk-connect");

        public static IEnumerable<FeatureDescriptor> GetAll()
        {
            yield return CatalogUpdating;
            yield return ImportEduPrograms;
            yield return Outbox;
            yield return ProcessCustomerUsers;
            yield return ProgramHeadNotifications;
            yield return ProtectionInvitations;
            yield return RunDailyTasks;
            yield return SendNotifications;
            yield return ServiceBusReceiver;
        }
    }
}
