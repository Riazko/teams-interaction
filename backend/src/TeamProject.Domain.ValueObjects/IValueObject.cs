namespace TeamProject.Domain.ValueObjects
{
    public interface IValueObject<TSelf, TInner> where TSelf : IValueObject<TSelf, TInner>
    {
        TInner Value { get; }

        static abstract TSelf Create(TInner value);

        static abstract bool Validate(TInner value, out string? errorMessage);
    }
}
