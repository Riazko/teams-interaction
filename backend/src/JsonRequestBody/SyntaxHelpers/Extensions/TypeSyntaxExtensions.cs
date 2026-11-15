using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace JsonRequestBody.SyntaxHelpers.Extensions
{
    internal static class TypeSyntaxExtensions
    {
        /// <summary>
        /// Метод для получения Nullable версии типа
        /// </summary>
        public static TypeSyntax AsNullable(this TypeSyntax type) => NullableType(type);

        /// <summary>
        /// Объявление переменной с явно указанным типом: <code>VarType variable = value;</code>
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="initializer"></param>
        /// <returns></returns>
        public static (LocalDeclarationStatementSyntax Statement, IdentifierNameSyntax Reference) DeclareVariable(this TypeSyntax type, string name, ExpressionSyntax initializer)
        {
            var identifier = Identifier(name);

            var statement = LocalDeclarationStatement(
                VariableDeclaration(type)
                .WithVariables(
                    SingletonSeparatedList(
                        VariableDeclarator(identifier)
                        .WithInitializer(EqualsValueClause(initializer))
                    )
                )
            );

            var reference = IdentifierName(identifier);

            return (statement, reference);
        }

        /// <summary>
        /// Генерирует вызов конструктора без параметров: <code>new ClassName()</code>
        /// </summary>
        public static ObjectCreationExpressionSyntax New(this TypeSyntax type)
        {
            return ObjectCreationExpression(type)
                .WithArgumentList(ArgumentList());
        }

        /// <summary>
        /// Генерирует вызов конструктора с аргументами: <code>new ClassName(arg1, arg2)</code>
        /// </summary>
        public static ObjectCreationExpressionSyntax New(this TypeSyntax type, params ExpressionSyntax[] args)
        {
            return ObjectCreationExpression(type)
                .WithArgumentList(args.AsArguments()); // Используем наш прошлый хелпер AsArguments()
        }

        /// <summary>
        /// Обращение к статическому свойству типа: <code>Type.PropertyName</code>
        /// </summary>
        public static MemberAccessExpressionSyntax GetStaticProperty(this TypeSyntax type, string propertyName)
        {
            return MemberAccessExpression(
                SyntaxKind.SimpleMemberAccessExpression,
                type,
                IdentifierName(propertyName)
            );
        }

        /// <summary>
        /// Вызов статического метода: <code>ClassName.MethodName(arg1, arg2)</code>
        /// </summary>
        public static InvocationExpressionSyntax CallStatic(this TypeSyntax type, string name, params ExpressionSyntax[] args)
        {
            return InvocationExpression(
                MemberAccessExpression(SyntaxKind.SimpleMemberAccessExpression, type, IdentifierName(name)),
                args.AsArguments()
            );
        }

        /// <summary>
        /// Создание параметра: <code>int myParam</code>
        /// </summary>
        public static (ParameterSyntax Parameter, IdentifierNameSyntax Reference) AsParameter(this TypeSyntax type, string name)
        {
            var identifier = Identifier(name);

            var parameter = Parameter(identifier).WithType(type);

            var reference = IdentifierName(identifier);

            return (parameter, reference);
        }

        /// <summary>
        /// Создание out-параметра: <code>out int myParam</code>
        /// </summary>
        public static (ParameterSyntax Parameter, IdentifierNameSyntax Reference) AsOutParameter(this TypeSyntax type, string name)
        {
            var identifier = Identifier(name);

            var parameter = Parameter(identifier)
                .WithType(type)
                .WithModifiers(TokenList(Token(SyntaxKind.OutKeyword)));

            var reference = IdentifierName(identifier);

            return (parameter, reference);
        }

        /// <summary>
        /// Создание ref-параметра: <code>ref int myParam</code>
        /// </summary>
        public static (ParameterSyntax Parameter, IdentifierNameSyntax Reference) AsRefParameter(this TypeSyntax type, string name)
        {
            var identifier = Identifier(name);

            var parameter = Parameter(identifier)
                .WithType(type)
                .WithModifiers(TokenList(Token(SyntaxKind.RefKeyword)));

            var reference = IdentifierName(identifier);

            return (parameter, reference);
        }

        /// <summary>
        /// Превращает любой тип T в List{T} с полной квалификацией
        /// </summary>
        public static TypeSyntax AsListType(this TypeSyntax itemType)
        {
            NameSyntax namespaceName = ParseName("global::System.Collections.Generic");

            GenericNameSyntax genericList = GenericName("List")
                .WithTypeArgumentList(TypeArgumentList(SingletonSeparatedList(itemType)));

            return QualifiedName(namespaceName, genericList);
        }

        /// <summary>
        /// Создает Dictionary{Key, Value} на основе двух TypeSyntax
        /// </summary>
        public static TypeSyntax AsDictionaryType(this TypeSyntax keyType, TypeSyntax valueType)
        {
            NameSyntax namespaceName = ParseName("global::System.Collections.Generic");

            GenericNameSyntax genericDict = GenericName("Dictionary")
                .WithTypeArgumentList(TypeArgumentList(SeparatedList([keyType, valueType])));

            return QualifiedName(namespaceName, genericDict);
        }

        /// <summary>
        /// Обобщенный хелпер для дженериков
        /// </summary>
        public static TypeSyntax AsGenericType(this TypeSyntax genericArgument, string fullNamespace, string genericClassName)
        {
            NameSyntax namespaceName = ParseName(fullNamespace);

            GenericNameSyntax genericClass = GenericName(genericClassName)
                .WithTypeArgumentList(TypeArgumentList(SingletonSeparatedList(genericArgument)));

            return QualifiedName(namespaceName, genericClass);
        }

        /// <summary>
        /// Генерирует: T cleanedVar = dirtyVar ?? defaultValue;
        /// </summary>
        public static (LocalDeclarationStatementSyntax Statement, IdentifierNameSyntax Reference) DeclareCleanedWithCoalesce(this TypeSyntax type, string cleanedName, IdentifierNameSyntax dirtyVarRef, ExpressionSyntax defaultValue)
        {
            // выражение: dirtyVar ?? defaultValue
            var coalesceExpression = BinaryExpression(SyntaxKind.CoalesceExpression, dirtyVarRef, defaultValue);

            return type.DeclareVariable(cleanedName, coalesceExpression);
        }
    }
}
