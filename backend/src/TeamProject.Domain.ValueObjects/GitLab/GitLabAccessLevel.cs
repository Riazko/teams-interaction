namespace TeamProject.Domain.ValueObjects.GitLab
{
    [JsonConverter(typeof(GitLabAccessLevelJsonConverter))]
    public class GitLabAccessLevel : IEquatable<GitLabAccessLevel>
    {
        private readonly int accessLevel;

        private GitLabAccessLevel(int accessLevel)
        {
            this.accessLevel = accessLevel;
        }

        public override string ToString() => accessLevel.ToString();

        public override int GetHashCode() => accessLevel.GetHashCode();

        public override bool Equals(object? obj) => Equals(obj as GitLabAccessLevel);

        public bool Equals(GitLabAccessLevel? other) => other is not null && other.accessLevel == accessLevel;

        public static bool operator ==(GitLabAccessLevel? left, GitLabAccessLevel? right) => left is null ? right is null : left.Equals(right);

        public static bool operator !=(GitLabAccessLevel? left, GitLabAccessLevel? right) => !(left is null ? right is null : left.Equals(right));

        public static readonly GitLabAccessLevel NoAccess = new(0);
        public static readonly GitLabAccessLevel Minimal = new(5);
        public static readonly GitLabAccessLevel Guest = new(10);
        public static readonly GitLabAccessLevel Reporter = new(20);
        public static readonly GitLabAccessLevel Developer = new(30);
        public static readonly GitLabAccessLevel Maintainer = new(40);
        public static readonly GitLabAccessLevel Owner = new(50);

        public static GitLabAccessLevel Load(int value)
        {
            return value switch
            {
                0 => NoAccess,
                5 => Minimal,
                10 => Guest,
                20 => Reporter,
                30 => Developer,
                40 => Maintainer,
                50 => Owner,
                _ => throw new ArgumentException("Unknown access level identifier"),
            };
        }

        public static int Save(GitLabAccessLevel value)
        {
            return value.accessLevel;
        }

        internal class GitLabAccessLevelJsonConverter : IntValueObjectJsonConverter<GitLabAccessLevel>
        {
            public GitLabAccessLevelJsonConverter() : base(Load, Save) { }
        }

        public static bool TryParse(string value, out GitLabAccessLevel? result)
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
                result = new GitLabAccessLevel(id);

                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
