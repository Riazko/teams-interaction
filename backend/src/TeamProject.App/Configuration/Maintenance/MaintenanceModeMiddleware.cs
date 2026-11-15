namespace TeamProject.App.Configuration.Maintenance
{
    internal class MaintenanceModeMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, MaintenanceMode maintenanceMode)
        {
            if (maintenanceMode.Enabled)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new { error = "Проводится техническое обслуживание сервера. Пожалуйста, повторите запрос через пару минут." });

                return; // Прерываем выполнение, запрос до контроллера не дойдет
            }

            await next(context);
        }
    }
}
