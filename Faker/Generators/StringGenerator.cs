using Faker.Core;

namespace Faker.Generators;

public class StringGenerator : IValueGenerator
{
    private const int MinLength = 5;
    private const int MaxLength = 15;

    public object Generate(Type typeToGenerate, GeneratorContext context)
    {
        int length = context.Random.Next(MinLength, MaxLength + 1);
        char[] chars = new char[length];
        for (int i = 0; i < length; i++)
            chars[i] = (char)context.Random.Next('a', 'z' + 1);
        return new string(chars);
    }

    public bool CanGenerate(Type type)
        => type == typeof(string);
}