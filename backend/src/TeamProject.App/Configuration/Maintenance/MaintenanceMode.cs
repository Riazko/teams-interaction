namespace TeamProject.App.Configuration.Maintenance
{
    /// <summary>
    /// Признак нахождения системы в режиме технического обслуживания
    /// </summary>
    /// <remarks>
    /// Например, на время миграции данных, когда нужно временно запретить доступ к Web API
    /// </remarks>
    internal class MaintenanceMode
    {
        /// <summary>
        /// Система находится в режиме технического обслуживания?
        /// </summary>
        public bool Enabled { get; set; } = false;
    }
}
