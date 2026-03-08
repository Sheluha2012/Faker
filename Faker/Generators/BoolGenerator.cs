using Faker.Core;

namespace Faker.Generators;

public class BoolGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => context.Random.Next(2) == 1;

    public bool CanGenerate(Type type)
        => type == typeof(bool);
}