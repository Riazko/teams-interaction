namespace TeamProject.Infrastructure.Orleans.Storage
{
    /// <summary>
    /// Версия сущности
    /// </summary>
    public sealed class EntityVersion(long value) : IEquatable<EntityVersion>
    {
        /// <summary>
        /// Текущее значение версии сущности
        /// </summary>
        public long Value => value;

        private readonly static EntityVersion initial = new(1);

        /// <summary>
        /// Начальное значение версии
        /// </summary>
        public static EntityVersion Initial => initial;

        /// <summary>
        /// Следующее значение
        /// </summary>
        public EntityVersion Next => new(Value + 1);

        /// <summary>
        /// Получить из значение Orleans State ETag
        /// </summary>
        /// <param name="eTag"></param>
        /// <returns></returns>
        public static EntityVersion FromETag(string eTag) => new(long.Parse(eTag));

        public override string ToString() => value.ToString();

        public override int GetHashCode() => value.GetHashCode();

        public override bool Equals(object? obj) => obj is EntityVersion entityVersion && Equals(entityVersion);

        public bool Equals(EntityVersion? other) => other is not null && Value.Equals(other.Value);

        public static bool operator ==(EntityVersion left, EntityVersion right) => left.Equals(right);

        public static bool operator !=(EntityVersion left, EntityVersion right) => !left.Equals(right);
    }
}
