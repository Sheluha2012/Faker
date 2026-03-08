using Faker.Core;

namespace Faker.Generators;

public class DoubleGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => context.Random.NextDouble() * double.MaxValue;

    public bool CanGenerate(Type type)
        => type == typeof(double);
}