namespace DynamicConnectionString.Data;

public interface IConnectionStringResolver
{
    string Resolve(string? connectionString = null);
}