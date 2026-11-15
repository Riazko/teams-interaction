using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Tests.OrleansTests.Examples;
using TeamProject.Tests.ValueObjectTests.Mocks;

namespace TeamProject.Tests.OrleansTests
{
    public class ValueObjectSerializationTests
    {
        private readonly Serializer _serializer;

        public ValueObjectSerializationTests()
        {
            var assembly = typeof(ExampleClass).Assembly;

            var services = new ServiceCollection();

            services.AddSerializer(serializerBuilder =>
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                serializerBuilder.AddJsonSerializer(type => type.Namespace is not null && type.Namespace.StartsWith("TeamProject"), jsonOptions);
            });

            var serviceProvider = services.BuildServiceProvider();

            var lifecycleParticipants = serviceProvider.GetServices<ILifecycleParticipant<ISiloLifecycle>>();

            // Создаем заглушку жизненного цикла для теста и триггерим старт
            var testLifecycle = new TestSiloLifecycle();
            foreach (var participant in lifecycleParticipants)
            {
                participant.Participate(testLifecycle);
            }
            testLifecycle.FireStageAsync(ServiceLifecycleStage.RuntimeInitialize).GetAwaiter().GetResult();

            _serializer = serviceProvider.GetRequiredService<Serializer>();
        }

        [Fact]
        public void Serialize_IntBasedValueObject_ShouldRoundTripCorrectly()
        {
            // Тестируем Varint-сжатие Orleans на маленьких и больших числах
            var smallId = new ProjectId(42);
            var largeId = new ProjectId(123456789);

            var smallResult = RoundTrip(smallId);
            var largeResult = RoundTrip(largeId);

            smallResult.Should().Be(smallId);
            largeResult.Should().Be(largeId);
        }

        [Fact]
        public void Serialize_GuidBasedValueObject_ShouldRoundTripCorrectly()
        {
            var original = new InstanceId(Guid.NewGuid());

            var result = RoundTrip(original);

            result.Should().Be(original);
        }

        // --- 2. ТЕСТЫ НА КОЛЛЕКЦИИ (МАССИВЫ И СПИСКИ) ---

        [Fact]
        public void Serialize_ListOfValueObjects_ShouldRoundTripCorrectly()
        {
            var originalList = new List<EmailAddress>
            {
                new("test1@test.com"),
                new("test2@test.com"),
            };

            var result = RoundTrip(originalList);

            result.Should().HaveCount(2);
            result.Should().ContainInOrder(originalList);
        }

        [Fact]
        public void Serialize_ArrayOfValueObjectsWithNulls_ShouldRoundTripCorrectly()
        {
            // Массив Nullable элементов — проверяем, как кодек переключается между элементами списка
            var originalArray = new EmailAddress?[]
            {
                new("first@test.com"),
                null,
                new("third@test.com"),
            };

            var result = RoundTrip(originalArray);

            result.Should().HaveCount(3);
            result[0].Should().Be(originalArray[0]);
            result[1].Should().BeNull();
            result[2].Should().Be(originalArray[2]);
        }

        // --- 3. ТЕСТ НА ИНТЕГРАЦИЮ В DTO (КЛАССЫ-КОНТЕЙНЕРЫ) ---

        [Fact]
        public void Serialize_DtoWithVariousValueObjects_ShouldRoundTripCorrectly()
        {
            var dto = new ExampleClass
            {
                ProjectId = new(99),
                PrimaryEmail = new("user@test.com"),
                SecondaryEmail = null, // Проверка Nullable свойства в классе
                UserGuid = new(Guid.NewGuid()),
            };

            var result = RoundTrip(dto);

            result.Should().NotBeNull();
            result.ProjectId.Should().Be(dto.ProjectId);
            result.UserGuid.Should().Be(dto.UserGuid);
            result.PrimaryEmail.Should().Be(dto.PrimaryEmail);
            result.SecondaryEmail.Should().BeNull();
        }

        // Хелпер для быстрой сериализации/десериализации в рамках теста
        private T RoundTrip<T>(T value)
        {
            var bytes = _serializer.SerializeToArray(value);
            return _serializer.Deserialize<T>(bytes);
        }
    }
}