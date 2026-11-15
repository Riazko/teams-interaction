namespace GuidVersion7
{
    public static class GuidFactory
    {
        public static Guid CreateVersion7()
        {
            return UUIDNext.Uuid.NewDatabaseFriendly(UUIDNext.Database.PostgreSql);
        }
    }
}
