using Faker.Core;

namespace Faker.Generators;

public class DateTimeGenerator : IValueGenerator
{
    public object Generate(Type typeToGenerate, GeneratorContext context)
    {
        long ticks = (long)(context.Random.NextDouble() * DateTime.MaxValue.Ticks);
        return new DateTime(ticks);
    }

    public bool CanGenerate(Type type)
        => type == typeof(DateTime);
}