using Microsoft.AspNetCore.Cors.Infrastructure;

namespace TeamProject.App.Configuration.Presets
{
    public static class CorsPolicies
    {
        static CorsPolicies()
        {
            var corsPolicyAllowAny = new CorsPolicyBuilder()
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
                .Build();

            allowAny = new CorsPolicyItem("CorsPolicyAllowAny", corsPolicyAllowAny);
        }

        private static readonly CorsPolicyItem allowAny;

        public static CorsPolicyItem AllowAny => allowAny;

        public record CorsPolicyItem(string Name, CorsPolicy Policy);
    }
}
