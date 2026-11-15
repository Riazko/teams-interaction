namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit
{
    [GenerateSerializer]
    public class RabbitConnectionOptions
    {
        [Id(0)]
        public string Host { get; set; } = null!;

        [Id(1)]
        public int Port { get; set; }

        [Id(2)]
        public string VirtualHost { get; set; } = null!;

        [Id(3)]
        public string Username { get; set; } = null!;

        [Id(4)]
        public string Password { get; set; } = null!;
    }
}
