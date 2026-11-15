namespace TeamProject.Infrastructure.Orleans.Streams.Rabbit.Serializers
{
    internal static class OrleansStreamIdSerializer
    {
        private const string EmptyNamespaceMarker = "null";

        /// <summary>
        /// Кодирует StreamId в строку для RabbitMQ
        /// </summary>
        public static string Serialize(StreamId streamId)
        {
            string ns = streamId.GetNamespace() ?? EmptyNamespaceMarker;

            // В Orleans 10.1 мы проверяем внутренний тип ключа
            // (GetKeyAsString() возвращает текстовое представление, но мы можем распознать формат)
            string keyStr = streamId.GetKeyAsString();

            if (long.TryParse(keyStr, out _))
            {
                return $"{ns}/int:{keyStr}";
            }

            if (Guid.TryParse(keyStr, out _))
            {
                return $"{ns}/guid:{keyStr}";
            }

            return $"{ns}/str:{keyStr}";
        }

        /// <summary>
        /// Десериализует строку из RabbitMQ обратно в правильный StreamId
        /// </summary>
        public static StreamId Deserialize(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value));
            }

            string? ns = null;
            string keyPart;
            string? keyType = null;
            string keyValue;

            // Разделяем по первому слешу на Namespace и KeyPart
            int slashIndex = value.IndexOf('/');

            if (slashIndex == -1)
            {
                keyPart = value;
            }
            else
            {
                ns = value[..slashIndex];
                keyPart = value[(slashIndex + 1)..];
            }

            if (ns == EmptyNamespaceMarker)
            {
                ns = null;
            }

            // Разделяем KeyPart на Тип и Значение
            int colonIndex = keyPart.IndexOf(':');

            if (colonIndex == -1)
            {
                keyValue = keyPart;
            }
            else
            {
                keyType = keyPart[..colonIndex];
                keyValue = keyPart[(colonIndex + 1)..];
            }

            return keyType switch
            {
                "int" => StreamId.Create(ns!, long.Parse(keyValue)),
                "guid" => StreamId.Create(ns!, Guid.Parse(keyValue)),
                _ => StreamId.Create(ns!, keyValue)
            };
        }
    }
}
