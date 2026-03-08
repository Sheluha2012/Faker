using Faker.Core;
using System.Collections;

namespace Faker.Generators;

public class ListGenerator : IValueGenerator
{
    private const int MinCount = 1;
    private const int MaxCount = 10;

    public object Generate(Type typeToGenerate, GeneratorContext context)
    {
        Type elementType = typeToGenerate.IsArray
            ? typeToGenerate.GetElementType()!
            : typeToGenerate.GetGenericArguments()[0];

        int count = context.Random.Next(MinCount, MaxCount + 1);

        if (typeToGenerate.IsArray)
        {
            var array = Array.CreateInstance(elementType, count);
            for (int i = 0; i < count; i++)
                array.SetValue(context.Faker.Create(elementType), i);
            return array;
        }

        var listType = typeof(List<>).MakeGenericType(elementType);
        var list = (IList)Activator.CreateInstance(listType)!;
        for (int i = 0; i < count; i++)
            list.Add(context.Faker.Create(elementType));
        return list;
    }

    public bool CanGenerate(Type type)
    {
        if (type.IsArray)
            return true;

        if (!type.IsGenericType)
            return false;

        var definition = type.GetGenericTypeDefinition();
        return definition == typeof(List<>)
            || definition == typeof(IList<>)
            || definition == typeof(ICollection<>)
            || definition == typeof(IEnumerable<>);
    }
}