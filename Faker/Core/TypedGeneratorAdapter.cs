namespace Faker.Core;

public class TypedGeneratorAdapter<T> : IValueGenerator
{
    private readonly ITypedGenerator<T> _generator;

    public TypedGeneratorAdapter(ITypedGenerator<T> generator)
    {
        _generator = generator;
    }

    public object Generate(Type typeToGenerate, GeneratorContext context)
        => _generator.Generate()!;

    public bool CanGenerate(Type type)
        => type == typeof(T);
}