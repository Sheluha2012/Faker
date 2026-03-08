using Faker.Core;

namespace Faker.Generators;

public class FloatGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => (float)(context.Random.NextDouble() * float.MaxValue);

    public bool CanGenerate(Type type)
        => type == typeof(float);
}