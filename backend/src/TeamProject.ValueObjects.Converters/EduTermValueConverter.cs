using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Domain.ValueObjects.Converters
{
    /// <summary>
    /// Конвертер для сохранения в БД объектов EduTerm
    /// </summary>
    public class EduTermValueConverter : ValueConverter<EduTerm, int>
    {
        public EduTermValueConverter() : base(x => x.GetValue(), x => new EduTerm(x))
        {
        }
    }
}
