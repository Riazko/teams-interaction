namespace TeamProject.Domain.ValueObjects.GitLab
{
    [JsonConverter(typeof(GitLabUserIdJsonConverter))]
    public sealed class GitLabUserId(int value) : IEquatable<GitLabUserId>
    {
        public int Value { get; } = value;

        public override string ToString()
        {
            return Value.ToString();
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as GitLabUserId);
        }

        public bool Equals(GitLabUserId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(GitLabUserId? left, GitLabUserId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(GitLabUserId? left, GitLabUserId? right) => !(left is null ? right is null : left.Equals(right));

        internal class GitLabUserIdJsonConverter : IntValueObjectJsonConverter<GitLabUserId>
        {
            public GitLabUserIdJsonConverter() : base(x => new GitLabUserId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out GitLabUserId? result)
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
                result = new GitLabUserId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
