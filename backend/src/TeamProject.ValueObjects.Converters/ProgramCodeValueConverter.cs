using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.EduProgram;

namespace TeamProject.Domain.ValueObjects.Converters
{
    public class ProgramCodeValueConverter : ValueConverter<ProgramCode, string>
    {
        public ProgramCodeValueConverter() : base(x => x.Value, x => new ProgramCode(x))
        {
        }
    }
}
