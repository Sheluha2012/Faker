namespace Faker.Core;

public interface ITypedGenerator<T>
{
    T Generate();
}