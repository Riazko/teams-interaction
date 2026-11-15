using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.EduProgram;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProgramUuidValueConverter : ValueConverter<ProgramUuid, string>
    {
        public ProgramUuidValueConverter() : base(x => x.Value, x => new ProgramUuid(x))
        {
        }
    }
}
