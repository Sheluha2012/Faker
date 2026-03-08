using Faker.Core;

namespace Faker.Generators;

public class CharGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
        => (char)context.Random.Next('a', 'z' + 1);

    public bool CanGenerate(Type type)
        => type == typeof(char);
}