namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit.Serializers
{
    internal class JsonOrleansStreamSerializerException : Exception
    {
        public JsonOrleansStreamSerializerException(string message) : base(message) { }

        public JsonOrleansStreamSerializerException(string message, Exception innerException) : base(message, innerException) { }
    }
}
