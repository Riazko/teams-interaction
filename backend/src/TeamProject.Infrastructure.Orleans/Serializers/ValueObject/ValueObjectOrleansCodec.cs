using Orleans.Serialization;
using Orleans.Serialization.Buffers;
using Orleans.Serialization.Cloning;
using Orleans.Serialization.Codecs;
using Orleans.Serialization.Serializers;
using Orleans.Serialization.WireProtocol;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace TeamProject.Infrastructure.Orleans.Serializers.ValueObject
{
    public class ValueObjectOrleansCodec(CodecProvider codecProvider) : IGeneralizedCodec, IGeneralizedCopier, ITypeFilter
    {
        // Кэш функций для быстрого извлечения свойства Value (без рефлексии на каждый вызов)
        private static readonly ConcurrentDictionary<Type, Func<object, object>> ValueGetters = new();

        // Кэш фабрик для быстрого конструирования новых объектов (через конструктор)
        private static readonly ConcurrentDictionary<Type, Func<object, object>> ObjectActivators = new();

        // 1. Метод фильтрации типов
        public bool IsSupportedType(Type type)
        {
            // Укажите ваше пространство имен, где лежат сотни ValueObject
            return type.Namespace != null && type.Namespace.StartsWith("TeamProject.Domain.ValueObjects");
        }

        public bool? IsTypeAllowed(Type type)
        {
            return IsSupportedType(type);
        }

        // 2. Метод глубокого копирования внутри одного Сило
        public object? DeepCopy(object? input, CopyContext context)
        {
            // Так как ValueObject иммутабельны по определению, 
            // их безопаснее и в разы быстрее возвращать "as is" без клонирования.
            return input;
        }

        // 3. Сериализация (Запись объекта в буфер)
        public void WriteField<TBufferWriter>(ref Writer<TBufferWriter> writer, uint fieldIdDelta, Type expectedType, object value) where TBufferWriter : System.Buffers.IBufferWriter<byte>
        {
            if (value is null)
            {
                writer.WriteFieldHeader(fieldIdDelta, expectedType, value?.GetType(), WireType.Reference);
                writer.WriteVarInt32(0); // 0 означает Reference к null
                return;
            }

            // Извлекаем внутреннее значение (string, int и т.д.)
            var type = value.GetType();
            var getter = ValueGetters.GetOrAdd(type, CreateGetterDelegate);
            object rawValue = getter(value);

            if (rawValue is null)
            {
                writer.WriteFieldHeader(fieldIdDelta, expectedType, value?.GetType(), WireType.Reference);
                writer.WriteVarInt32(0); // 0 означает Reference к null
                return;
            }

            // Получаем кодек Orleans для внутреннего типа (например, string или int)
            var underlyingType = rawValue.GetType();
            var codec = codecProvider.GetCodec(underlyingType);

            // Записываем заголовок поля (Orleans должен знать, что это наш ValueObject)
            writer.WriteFieldHeader(fieldIdDelta, expectedType, type, WireType.LengthPrefixed);

            // Записываем внутреннее значение внутрь этого поля
            codec.WriteField(ref writer, 0, underlyingType, rawValue);
        }

        // 4. Десериализация (Чтение объекта из буфера)
        public object ReadValue<TInput>(ref Reader<TInput> reader, Field field)
        {
            if (field.WireType == WireType.Reference)
            {
                reader.ReadVarUInt32(); // Пропускаем ссылку (обычно null)
                return null!;
            }

            // Читаем заголовок внутреннего поля
            var innerField = reader.ReadFieldHeader();

            // Получаем кодек для типа внутреннего поля
            var codec = codecProvider.GetCodec(innerField.FieldType);
            object rawValue = codec.ReadValue(ref reader, innerField);

            if (rawValue is null) return null!;

            // Создаем целевой ValueObject через скомпилированный делегат конструктора
            var activator = ObjectActivators.GetOrAdd(field.FieldType, CreateActivatorDelegate);

            return activator(rawValue);
        }

        #region Генерирование быстрых делегатов через Expression Trees

        private static Func<object, object> CreateGetterDelegate(Type type)
        {
            var property = type.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance) ?? throw new InvalidOperationException($"Тип {type.FullName} не содержит свойства 'Value'");

            var param = Expression.Parameter(typeof(object), "obj");
            var castObj = Expression.Convert(param, type);
            var propAccess = Expression.Property(castObj, property);
            var castResult = Expression.Convert(propAccess, typeof(object));

            return Expression.Lambda<Func<object, object>>(castResult, param).Compile();
        }

        private static Func<object, object> CreateActivatorDelegate(Type type)
        {
            var property = type.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance) ?? throw new InvalidOperationException($"Тип {type.FullName} не содержит свойства 'Value'");

            var ctor = type.GetConstructor([property.PropertyType]) ?? throw new InvalidOperationException($"Тип {type.FullName} не содержит конструктора, принимающего {property.PropertyType.Name}");

            var param = Expression.Parameter(typeof(object), "rawValue");
            var castParam = Expression.Convert(param, property.PropertyType);
            var createObj = Expression.New(ctor, castParam);
            var castResult = Expression.Convert(createObj, typeof(object));

            return Expression.Lambda<Func<object, object>>(castResult, param).Compile();
        }

        #endregion
    }
}
