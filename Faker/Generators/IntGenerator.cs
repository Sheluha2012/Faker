using Faker.Core;

namespace Faker.Generators;

public class IntGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => context.Random.Next(int.MinValue, int.MaxValue);

    public bool CanGenerate(Type type)
        => type == typeof(int);
}