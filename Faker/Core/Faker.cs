using Faker.Generators;
using System.Reflection;

namespace Faker.Core;

public class Faker
{
    private readonly FakerConfig _config;
    private readonly List<IValueGenerator> _generators;
    private readonly HashSet<Type> _typesInProgress;
    private readonly Random _random;

    public Faker(FakerConfig? config = null)
    {
        _config = config ?? new FakerConfig();
        _random = new Random();
        _typesInProgress = new HashSet<Type>();
        _generators = new List<IValueGenerator>
        {
            new IntGenerator(),
            new LongGenerator(),
            new DoubleGenerator(),
            new FloatGenerator(),
            new BoolGenerator(),
            new CharGenerator(),
            new StringGenerator(),
            new DateTimeGenerator(),
            new ListGenerator(),
        };
    }

    public T Create<T>()
    {
        return (T)Create(typeof(T));
    }

    public object Create(Type t)
    {
        var context = new GeneratorContext(_random, this);

        var generator = _generators.FirstOrDefault(g => g.CanGenerate(t));
        if (generator != null)
            return generator.Generate(t, context);

        if (!t.IsValueType)
        {
            if (_typesInProgress.Contains(t))
                return GetDefaultValue(t);
            _typesInProgress.Add(t);
        }

        try
        {
            return CreateObject(t);
        }
        finally
        {
            if (!t.IsValueType)
                _typesInProgress.Remove(t);
        }
    }

    private object CreateObject(Type t)
    {
        var constructors = t.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .OrderByDescending(c => c.GetParameters().Length)
            .ToList();

        if (constructors.Count == 0)
            return GetDefaultValue(t);

        object? obj = null;
        ConstructorInfo? usedConstructor = null;

        foreach (var constructor in constructors)
        {
            try
            {
                var parameters = constructor.GetParameters()
                    .Select(p => GetValueForMember(t, p.Name!, p.ParameterType))
                    .ToArray();
                obj = constructor.Invoke(parameters);
                usedConstructor = constructor;
                break;
            }
            catch
            {
                // Пробуем следующий конструктор
            }
        }

        if (obj == null)
            return GetDefaultValue(t);

        FillProperties(obj, t, usedConstructor);
        FillFields(obj, t, usedConstructor);

        return obj;
    }

    // Получаем значение для члена класса с учётом кастомного генератора из конфига
    private object GetValueForMember(Type classType, string memberName, Type memberType)
    {
        // Ищем кастомный генератор без учёта регистра
        var customGenerator = _config.GetGeneratorFor(classType, memberName);
        if (customGenerator == null)
        {
            // Пробуем с первой заглавной буквой (параметр конструктора name → свойство Name)
            var capitalizedName = char.ToUpper(memberName[0]) + memberName[1..];
            customGenerator = _config.GetGeneratorFor(classType, capitalizedName);
        }

        if (customGenerator != null)
        {
            var context = new GeneratorContext(_random, this);
            return customGenerator.Generate(memberType, context);
        }

        return Create(memberType);
    }

    private void FillProperties(object obj, Type t, ConstructorInfo? usedConstructor)
    {
        var constructorParamNames = usedConstructor?
            .GetParameters()
            .Select(p => p.Name?.ToLower())
            .ToHashSet() ?? new HashSet<string?>();

        var properties = t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && p.GetSetMethod() != null);

        foreach (var property in properties)
        {
            if (constructorParamNames.Contains(property.Name.ToLower()))
                continue;

            try
            {
                var value = GetValueForMember(t, property.Name, property.PropertyType);
                property.SetValue(obj, value);
            }
            catch { }
        }
    }

    private void FillFields(object obj, Type t, ConstructorInfo? usedConstructor)
    {
        var constructorParamNames = usedConstructor?
            .GetParameters()
            .Select(p => p.Name?.ToLower())
            .ToHashSet() ?? new HashSet<string?>();

        var fields = t.GetFields(BindingFlags.Public | BindingFlags.Instance);

        foreach (var field in fields)
        {
            if (constructorParamNames.Contains(field.Name.ToLower()))
                continue;

            try
            {
                var value = GetValueForMember(t, field.Name, field.FieldType);
                field.SetValue(obj, value);
            }
            catch { }
        }
    }

    private static object GetDefaultValue(Type t)
    {
        if (t.IsValueType)
            return Activator.CreateInstance(t)!;
        return null!;
    }
}