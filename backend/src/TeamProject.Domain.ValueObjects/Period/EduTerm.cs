namespace TeamProject.Domain.ValueObjects.Period
{
    /// <summary>
    /// Семестр учебного года
    /// </summary>
    [JsonConverter(typeof(EduTermJsonConverter))]
    public sealed class EduTerm : IEquatable<EduTerm>
    {
        private const int ID_AUTUMN = 1;
        private const int ID_SPRING = 2;

        public static readonly EduTerm Autumn = new(ID_AUTUMN);
        public static readonly EduTerm Spring = new(ID_SPRING);

        private readonly int value;

        public EduTerm(int value)
        {
            if (value != ID_AUTUMN && value != ID_SPRING)
            {
                throw new ArgumentException("Invalid semester number");
            }

            this.value = value;
        }

        public string Title
        {
            get
            {
                return value switch
                {
                    ID_AUTUMN => "Осенний",
                    ID_SPRING => "Весенний",
                    _ => throw new InvalidOperationException("Invalid semester"),
                };
            }
        }

        public int GetValue()
        {
            return value;
        }

        /// <summary>
        /// Получить длительность периода оценивания проекта в днях
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public int GetLengthOfPeriodForLeavingFeedbackInDays()
        {
            return value switch
            {
                ID_AUTUMN => 30,
                ID_SPRING => 60,
                _ => throw new InvalidOperationException("Invalid semester"),
            };
        }

        public override string ToString()
        {
            return Title;
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as EduTerm);
        }

        public bool Equals(EduTerm? other)
        {
            if (other is null)
            {
                return false;
            }

            return value == other.value;
        }

        public static bool operator ==(EduTerm? left, EduTerm? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(EduTerm? left, EduTerm? right) => !(left is null ? right is null : left.Equals(right));

        internal class EduTermJsonConverter : IntValueObjectJsonConverter<EduTerm>
        {
            public EduTermJsonConverter() : base(x => new EduTerm(x), x => x.GetValue()) { }
        }

        public static bool TryParse(string value, out EduTerm? result)
        {
            result = null;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (!int.TryParse(value, out var id))
            {
                return false;
            }

            try
            {
                result = new EduTerm(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
