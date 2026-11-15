using Microsoft.AspNetCore.Http;
using System.Reflection;
using TeamProject.Shared;

namespace TeamProject.Tests.Architecture
{
    public class EndpointsTest
    {
        [Theory]
        [MemberData(nameof(GetEndpointsData))]
        public void EndpointHandlerTest(Type type)
        {
            string methodName = "HandleAsync";

            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);

            Assert.NotNull(method);

            Assert.True(method.IsStatic, $"The method '{type.Name}.{methodName}' is not static");
            Assert.True(method.IsPrivate, $"The method '{type.Name}.{methodName}' is not private");

            Assert.Equal(typeof(Task<IResult>), method.ReturnType); //, $"Return type of '{type.Name}.{methodName}' is not 'Task<IResult>'");
        }

        [Theory]
        [MemberData(nameof(GetEndpointBindingTypesData))]
        public void IsBindingDefinedTest(Type type)
        {
            string methodName = "TryParse";

            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);

            Assert.NotNull(method);

            Assert.True(method.IsPublic);
            Assert.True(method.IsStatic);

            var parameters = method.GetParameters();

            Assert.Equal(2, parameters.Length);

            var parameter1 = parameters[0];
            var parameter2 = parameters[1];

            Assert.Multiple(() =>
            {
                Assert.Equal(typeof(string), parameter1.ParameterType);
                Assert.Equal(type, parameter2.ParameterType.GetElementType());
                Assert.True(parameter2.IsOut);
                Assert.True(parameter2.ParameterType.IsByRef);

                Assert.Equal(typeof(bool), method.ReturnType);
            });
        }

        public static TheoryData<Type> GetEndpointsData()
        {
            var data = new TheoryData<Type>();

            foreach (var endpoint in GetEndpoints())
            {
                data.Add(endpoint);
            }

            return data;
        }

        public static TheoryData<Type> GetEndpointBindingTypesData()
        {
            var data = new TheoryData<Type>();

            foreach (var type in GetEndpointBindingTypes())
            {
                data.Add(type);
            }

            return data;
        }

        private static IEnumerable<Type> GetEndpoints()
        {
            var endpointInterfaceType = typeof(IEndpoint);

            List<Type> endpoints = [];

            var appAssembly = Assembly.Load("TeamProject.App");

            endpoints.AddRange(appAssembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract && endpointInterfaceType.IsAssignableFrom(x)));

            foreach (var assemblyName in appAssembly.GetReferencedAssemblies())
            {
                var assembly = Assembly.Load(assemblyName);

                endpoints.AddRange(assembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract && endpointInterfaceType.IsAssignableFrom(x)));
            }

            return endpoints.AsEnumerable();
        }

        private static IEnumerable<Type> GetEndpointBindingTypes()
        {
            HashSet<Type> result = [];

            foreach (var type in GetEndpoints())
            {
                var method = type.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);

                if (method is not null)
                {
                    foreach (var parameter in method.GetParameters())
                    {
                        var parameterType = parameter.ParameterType;
                        var parameterNamespace = parameterType.Namespace;

                        if (parameterType.IsClass && parameterNamespace!.StartsWith("TeamProject.Domain.ValueObjects"))
                        {
                            result.Add(parameter.ParameterType);
                        }
                    }
                }
            }

            return result.AsEnumerable();
        }
    }
}