using System.Linq.Expressions;
using System.Reflection;

namespace Faker.Core;

public class FakerConfig
{
    private readonly Dictionary<(Type classType, string memberName), IValueGenerator> _customGenerators = new();

    public void Add<TClass, TValue, TGenerator>(Expression<Func<TClass, TValue>> memberExpression)
        where TGenerator : ITypedGenerator<TValue>, new()
    {
        string memberName = GetMemberName(memberExpression);
        var generator = new TypedGeneratorAdapter<TValue>(new TGenerator());
        _customGenerators[(typeof(TClass), memberName)] = generator;
    }

    public IValueGenerator? GetGeneratorFor(Type classType, string memberName)
    {
        _customGenerators.TryGetValue((classType, memberName), out var generator);
        return generator;
    }

    private static string GetMemberName<TClass, TValue>(Expression<Func<TClass, TValue>> expression)
    {
        if (expression.Body is MemberExpression memberExpr)
            return memberExpr.Member.Name;

        throw new ArgumentException("Expression must be a member expression (e.g. x => x.Name)");
    }
}