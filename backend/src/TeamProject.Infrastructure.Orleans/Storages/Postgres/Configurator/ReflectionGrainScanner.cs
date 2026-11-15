using System.Reflection;

namespace TeamProject.Infrastructure.Orleans.Storages.Postgres.Configurator
{
    /// <summary>
    /// Реализация с помощью рефлексии
    /// </summary>
    internal class ReflectionGrainScanner : IGrainScanner
    {
        private record StatefulGrainProperties(Type PrimaryKeyType, List<string> StateNames);

        private readonly Dictionary<string, Dictionary<Type, StatefulGrainProperties>> storages = [];

        /// <summary>
        /// Выполнить инициализацию сервиса, просканировав все типы сборки и составив карту соответствия имени хранилища, типа "зерна" и имен хранимых состояний
        /// </summary>
        internal void Scan()
        {
            var grainClassTypes = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(s => s.DefinedTypes)
                .Where(IsGrain);

            foreach (var grainClassType in grainClassTypes)
            {
                var primaryKeyType = GetGrainPrimaryKeyType(grainClassType);

                if (primaryKeyType is null)
                {
                    continue;
                }

                var grainStateStorages = new Dictionary<string, List<string>>();

                foreach (var constructor in grainClassType.GetConstructors(BindingFlags.Instance | BindingFlags.Public))
                {
                    foreach (var parameter in constructor.GetParameters())
                    {
                        // Проверяем, что параметр — это IPersistentState<>
                        if (parameter.ParameterType.IsGenericType && parameter.ParameterType.GetGenericTypeDefinition() == typeof(IPersistentState<>))
                        {
                            // Вытаскиваем TState из IPersistentState<TState>
                            var stateType = parameter.ParameterType.GetGenericArguments()[0];

                            // Вытаскиваем имя стейта из атрибута [PersistentState("stateName")]
                            var persistentStateAttributes = parameter
                                .GetCustomAttributes(typeof(PersistentStateAttribute))
                                .OfType<PersistentStateAttribute>();

                            foreach (var persistentStateAttribute in persistentStateAttributes)
                            {
                                if (storages.TryGetValue(persistentStateAttribute.StorageName, out var storageGrains))
                                {
                                    if (storageGrains.TryGetValue(grainClassType, out var grainProperties))
                                    {
                                        grainProperties.StateNames.Add(persistentStateAttribute.StateName);
                                    }
                                    else
                                    {
                                        storageGrains.Add(grainClassType, new StatefulGrainProperties(primaryKeyType, [persistentStateAttribute.StateName]));
                                    }
                                }
                                else
                                {
                                    storages.Add(persistentStateAttribute.StorageName, new Dictionary<Type, StatefulGrainProperties>()
                                    {
                                        { grainClassType, new StatefulGrainProperties(primaryKeyType, [persistentStateAttribute.StateName]) }
                                    });
                                }
                            }
                        }
                    }
                }
            }
        }

        public IReadOnlyDictionary<Type, Type> GetPrimaryKeyTypes(string storageName)
        {
            if (storages.TryGetValue(storageName, out var storageGrains))
            {
                return storageGrains.ToDictionary(x => x.Key, x => x.Value.PrimaryKeyType).AsReadOnly();
            }
            throw new InvalidOperationException($"Storage {storageName} does not have any persistent grain state");
        }

        public IReadOnlyDictionary<Type, IEnumerable<string>> GetStateNames(string storageName)
        {
            if (storages.TryGetValue(storageName, out var storageGrains))
            {
                return storageGrains.ToDictionary(x => x.Key, x => x.Value.StateNames.AsEnumerable()).AsReadOnly();
            }
            throw new InvalidOperationException($"Storage {storageName} does not have any persistent grain state");
        }

        private static Type? GetGrainPrimaryKeyType(Type grainClassType)
        {
            if (typeof(IGrainWithIntegerKey).IsAssignableFrom(grainClassType))
            {
                return typeof(long);
            }
            else if (typeof(IGrainWithGuidKey).IsAssignableFrom(grainClassType))
            {
                return typeof(Guid);
            }
            else if (typeof(IGrainWithStringKey).IsAssignableFrom(grainClassType))
            {
                return typeof(string);
            }
            else if (typeof(IGrainWithIntegerCompoundKey).IsAssignableFrom(grainClassType))
            {
                throw new ArgumentException("Compound keys for grains are not supported");
            }
            else if (typeof(IGrainWithGuidCompoundKey).IsAssignableFrom(grainClassType))
            {
                throw new ArgumentException("Compound keys for grains are not supported");
            }
            else
            {
                return null;
            }
        }

        private static bool IsGrain(Type type)
        {
            if (typeof(Grain).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract && !type.IsGenericTypeDefinition)
            {
                if (typeof(IGrainWithIntegerKey).IsAssignableFrom(type))
                {
                    return true;
                }
                else if (typeof(IGrainWithGuidKey).IsAssignableFrom(type))
                {
                    return true;
                }
                else if (typeof(IGrainWithStringKey).IsAssignableFrom(type))
                {
                    return true;
                }
                else if (typeof(IGrainWithIntegerCompoundKey).IsAssignableFrom(type))
                {
                    return true;
                }
                else if (typeof(IGrainWithGuidCompoundKey).IsAssignableFrom(type))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
