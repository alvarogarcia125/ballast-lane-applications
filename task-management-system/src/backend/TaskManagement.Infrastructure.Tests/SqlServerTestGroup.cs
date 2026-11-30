namespace TaskManagement.Infrastructure.Tests;

[CollectionDefinition(Name)]
public class SqlServerTestGroup : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "SqlServer";
}
