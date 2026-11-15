using System.Text;

namespace TeamProject.Integrations.ServiceBus.Implementation
{
    internal static class MemoryStreamExtensions
    {
        public static string ToUtf8String(this MemoryStream ms)
        {
            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}
