using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

namespace JsonRequestBody.Generators.Helpers
{
    internal static class TargetTypesCollector
    {
        public static IncrementalValueProvider<ImmutableArray<INamedTypeSymbol>> Collect(IncrementalGeneratorInitializationContext context)
        {
            // Поиск всех параметров методов, помеченных маркерным атрибутом
            var targetTypes = context.SyntaxProvider
                .ForAttributeWithMetadataName(EmbeddedTypeNames.JsonBodyAttribute, Predicate, Transform)
                .Where(static type => type is not null);

            var uniqueTypes = targetTypes
                .Collect()
                .Select(ToNotNullArray);

            return uniqueTypes;
        }

        private static bool Predicate(SyntaxNode node, CancellationToken cancellationToken)
        {
            return node is ParameterSyntax;
        }

        private static INamedTypeSymbol? Transform(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
        {
            var parameterSymbol = (IParameterSymbol)context.TargetSymbol;

            var parameterType = parameterSymbol.Type as INamedTypeSymbol;

            return parameterType?.OriginalDefinition;
        }

        private static ImmutableArray<INamedTypeSymbol> ToNotNullArray(ImmutableArray<INamedTypeSymbol?> types, CancellationToken cancellationToken)
        {
            return types
                .Distinct(SymbolEqualityComparer.Default) // SymbolEqualityComparer.Default — это единственный правильный способ сравнивать типы данных внутри Roslyn API
                .Cast<INamedTypeSymbol>()
                .ToImmutableArray();
        }
    }
}
