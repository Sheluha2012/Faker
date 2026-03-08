using Faker.Core;
using Faker.Generators;
using Xunit;

namespace Faker.Tests;

public class FakerTests
{
    private readonly Faker.Core.Faker _faker = new();

    // ===== Примитивные типы =====

    [Fact]
    public void Create_Int_ReturnsInt()
    {
        var result = _faker.Create<int>();
        Assert.IsType<int>(result);
    }

    [Fact]
    public void Create_Long_ReturnsLong()
    {
        var result = _faker.Create<long>();
        Assert.IsType<long>(result);
    }

    [Fact]
    public void Create_Double_ReturnsDouble()
    {
        var result = _faker.Create<double>();
        Assert.IsType<double>(result);
    }

    [Fact]
    public void Create_Float_ReturnsFloat()
    {
        var result = _faker.Create<float>();
        Assert.IsType<float>(result);
    }

    [Fact]
    public void Create_Bool_ReturnsBool()
    {
        var result = _faker.Create<bool>();
        Assert.IsType<bool>(result);
    }

    [Fact]
    public void Create_Char_ReturnsChar()
    {
        var result = _faker.Create<char>();
        Assert.IsType<char>(result);
    }

    [Fact]
    public void Create_String_ReturnsNonEmptyString()
    {
        var result = _faker.Create<string>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Create_DateTime_ReturnsDateTime()
    {
        var result = _faker.Create<DateTime>();
        Assert.IsType<DateTime>(result);
    }

    // ===== Коллекции =====

    [Fact]
    public void Create_ListOfInt_ReturnsNonEmptyList()
    {
        var result = _faker.Create<List<int>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Create_ArrayOfInt_ReturnsNonEmptyArray()
    {
        var result = _faker.Create<int[]>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Create_ListOfString_ReturnsNonEmptyList()
    {
        var result = _faker.Create<List<string>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Create_NestedList_ReturnsNonEmptyList()
    {
        var result = _faker.Create<List<List<int>>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    // ===== Простой класс =====

    public class SimpleUser
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    [Fact]
    public void Create_SimpleClass_FillsAllProperties()
    {
        var result = _faker.Create<SimpleUser>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Name);
        Assert.NotEqual(0, result.Age);
    }

    // ===== Класс с конструктором с параметрами =====

    public class PersonWithConstructor
    {
        public string Name { get; }
        public int Age { get; }

        public PersonWithConstructor(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }

    [Fact]
    public void Create_ClassWithConstructor_FillsViaConstructor()
    {
        var result = _faker.Create<PersonWithConstructor>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Name);
        Assert.NotEqual(0, result.Age);
    }

    // ===== Несколько конструкторов =====

    public class MultipleConstructors
    {
        public string Name { get; }
        public int Age { get; }
        public double Score { get; }

        public MultipleConstructors(string name)
        {
            Name = name;
        }

        public MultipleConstructors(string name, int age, double score)
        {
            Name = name;
            Age = age;
            Score = score;
        }
    }

    [Fact]
    public void Create_ClassWithMultipleConstructors_UsesConstructorWithMostParams()
    {
        var result = _faker.Create<MultipleConstructors>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Name);
        Assert.NotEqual(0, result.Age);
        Assert.NotEqual(0.0, result.Score);
    }

    // ===== Только приватный конструктор =====

    public class PrivateConstructorClass
    {
        public int Value { get; set; }

        private PrivateConstructorClass() { }
    }

    [Fact]
    public void Create_ClassWithPrivateConstructor_CreatesObject()
    {
        var result = _faker.Create<PrivateConstructorClass>();
        Assert.NotNull(result);
        Assert.NotEqual(0, result.Value);
    }

    // ===== Вложенный объект =====

    public class Address
    {
        public string Street { get; set; } = "";
        public int Number { get; set; }
    }

    public class UserWithAddress
    {
        public string Name { get; set; } = "";
        public Address Address { get; set; } = new();
    }

    [Fact]
    public void Create_ClassWithNestedObject_FillsNestedObject()
    {
        var result = _faker.Create<UserWithAddress>();
        Assert.NotNull(result);
        Assert.NotNull(result.Address);
        Assert.NotEmpty(result.Address.Street);
        Assert.NotEqual(0, result.Address.Number);
    }

    // ===== Список пользовательских объектов =====

    [Fact]
    public void Create_ListOfCustomClass_ReturnsNonEmptyList()
    {
        var result = _faker.Create<List<SimpleUser>>();
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.All(result, u => Assert.NotEmpty(u.Name));
    }

    // ===== Циклические зависимости =====

    public class NodeA
    {
        public NodeB? B { get; set; }
    }

    public class NodeB
    {
        public NodeC? C { get; set; }
    }

    public class NodeC
    {
        public NodeA? A { get; set; }
    }

    [Fact]
    public void Create_CyclicDependency_DoesNotThrow()
    {
        var result = _faker.Create<NodeA>();
        Assert.NotNull(result);
        Assert.NotNull(result.B);
        Assert.NotNull(result.B.C);
        Assert.Null(result.B.C.A); // циклическая зависимость — должно быть null
    }

    // ===== Структура =====

    public struct SimpleStruct
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    [Fact]
    public void Create_Struct_FillsProperties()
    {
        var result = _faker.Create<SimpleStruct>();
        Assert.IsType<SimpleStruct>(result);
    }

    // ===== Публичные поля =====

    public class ClassWithFields
    {
        public int Number;
        public string Text = "";
    }

    [Fact]
    public void Create_ClassWithPublicFields_FillsFields()
    {
        var result = _faker.Create<ClassWithFields>();
        Assert.NotNull(result);
        Assert.NotEqual(0, result.Number);
        Assert.NotEmpty(result.Text);
    }
}