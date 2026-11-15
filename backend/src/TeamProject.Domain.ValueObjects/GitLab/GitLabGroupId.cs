namespace TeamProject.Domain.ValueObjects.GitLab
{
    [JsonConverter(typeof(GitLabGroupIdJsonConverter))]
    public sealed class GitLabGroupId(int value) : IEquatable<GitLabGroupId>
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
            return Equals(obj as GitLabGroupId);
        }

        public bool Equals(GitLabGroupId? other)
        {
            if (other is null)
            {
                return false;
            }
            return Value == other.Value;
        }

        public static bool operator ==(GitLabGroupId? left, GitLabGroupId? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(GitLabGroupId? left, GitLabGroupId? right) => !(left is null ? right is null : left.Equals(right));

        internal class GitLabGroupIdJsonConverter : IntValueObjectJsonConverter<GitLabGroupId>
        {
            public GitLabGroupIdJsonConverter() : base(x => new GitLabGroupId(x), x => x.Value) { }
        }

        public static bool TryParse(string value, out GitLabGroupId? result)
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
                result = new GitLabGroupId(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
