using Faker.Core;

namespace Faker.Generators;

public class LongGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => (long)(context.Random.NextDouble() * (double)long.MaxValue);

    public bool CanGenerate(Type type)
        => type == typeof(long);
}