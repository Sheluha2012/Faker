using Faker.Core;
using Xunit;

namespace Faker.Tests;

public class FakerConfigTests
{
    // ===== Тестовые классы =====

    public class Foo
    {
        public string City { get; set; } = "";
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    public class Person
    {
        public string Name { get; }
        public int Age { get; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    // ===== Тестовые генераторы =====

    public class CityGenerator : ITypedGenerator<string>
    {
        public string Generate() => "Minsk";
    }

    public class NameGenerator : ITypedGenerator<string>
    {
        public string Generate() => "John";
    }

    // ===== Тесты =====

    [Fact]
    public void FakerConfig_CustomGenerator_UsedForProperty()
    {
        var config = new FakerConfig();
        config.Add<Foo, string, CityGenerator>(foo => foo.City);
        var faker = new Faker.Core.Faker(config);

        var result = faker.Create<Foo>();

        Assert.Equal("Minsk", result.City);
    }

    [Fact]
    public void FakerConfig_CustomGenerator_OnlyAffectsSpecifiedProperty()
    {
        var config = new FakerConfig();
        config.Add<Foo, string, CityGenerator>(foo => foo.City);
        var faker = new Faker.Core.Faker(config);

        var result = faker.Create<Foo>();

        // City должен быть "Minsk", а Name — случайная строка
        Assert.Equal("Minsk", result.City);
        Assert.NotEqual("Minsk", result.Name);
        Assert.NotEmpty(result.Name);
    }

    [Fact]
    public void FakerConfig_CustomGenerator_UsedForConstructorParameter()
    {
        var config = new FakerConfig();
        config.Add<Person, string, NameGenerator>(p => p.Name);
        var faker = new Faker.Core.Faker(config);

        var result = faker.Create<Person>();

        // NameGenerator должен использоваться для параметра конструктора name
        Assert.Equal("John", result.Name);
    }

    [Fact]
    public void FakerConfig_MultipleCustomGenerators_AllApplied()
    {
        var config = new FakerConfig();
        config.Add<Foo, string, CityGenerator>(foo => foo.City);
        config.Add<Foo, string, NameGenerator>(foo => foo.Name);
        var faker = new Faker.Core.Faker(config);

        var result = faker.Create<Foo>();

        Assert.Equal("Minsk", result.City);
        Assert.Equal("John", result.Name);
    }

    [Fact]
    public void FakerConfig_NoCustomGenerator_UsesDefault()
    {
        var config = new FakerConfig();
        var faker = new Faker.Core.Faker(config);

        var result = faker.Create<Foo>();

        Assert.NotEmpty(result.City);
        Assert.NotEmpty(result.Name);
        Assert.NotEqual(0, result.Age);
    }
}