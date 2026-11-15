using System.Buffers.Text;
using TeamProject.Shared.DTO.Incoming;

namespace TeamProject.Presentation.WebApi.Endpoints.Workspace.Documents.Validators
{
    internal static class FileValidator
    {
        public static bool IsValid(Base64SerializedFileDTO value)
        {
            if (string.IsNullOrEmpty(value.Name) || string.IsNullOrEmpty(value.Base64))
            {
                return false;
            }

            if (!Base64.IsValid(value.Base64))
            {
                return false;
            }

            return true;
        }

        public static readonly string[] VIDEO_FILE_EXTENSIONS = ["mp4", "m4v", "avi", "mov", "mkv", "wmv", "webm", "flv", "mpg", "mpeg", "mpeg4", "avchd", "f4v", "swf", "3gp", "3g2", "ogv", "vob", "m2ts", "mts", "ts", "asf"];
    }
}
