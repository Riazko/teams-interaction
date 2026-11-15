using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.EduProgram;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProgramIdValueConverter : ValueConverter<ProgramId, int>
    {
        public ProgramIdValueConverter() : base(x => x.Value, x => new ProgramId(x))
        {
        }
    }
}
