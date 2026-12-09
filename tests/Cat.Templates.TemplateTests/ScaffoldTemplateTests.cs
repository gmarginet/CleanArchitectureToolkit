using Cat.IntegrationTesting.PostgreSQL.NUnit;
using Cat.IntegrationTesting.SqlServer.NUnit;
using Microsoft.Data.SqlClient;
using Npgsql;

namespace Cat.Templates.TemplateTests;

/// <summary>
/// Runs the scaffold of a database first service with the template <c>EntityType.t4</c> on a real database. The tables of the service
/// are made from its SQL files, the entities are scaffolded again, and the result must build and save two new entities.
/// </summary>
public abstract class ScaffoldTemplateTests
{
    protected const string ServiceName = "ScaffoldDemo";

    private TemplateRunner _runner = null!;

    protected abstract string Database { get; }

    protected abstract string Provider { get; }

    protected abstract string BaseClass { get; }

    protected abstract string UseProvider { get; }

    protected abstract string ConnectionStringOfTheDatabase { get; }

    /// <summary>Runs the SQL files of the service on the database, the way the readme of the service says.</summary>
    protected abstract Task CreateTablesAsync(string serviceFolder);

    [OneTimeSetUp]
    public async Task InstallThePack()
    {
        if (string.IsNullOrWhiteSpace(TemplateRunner.PackPath) || string.IsNullOrWhiteSpace(TemplateRunner.PackageFeed))
        {
            Assert.Ignore("CAT_TEMPLATE_PACK and CAT_PACKAGE_FEED are not set. Run dotnet cake --target=TemplateTest.");
        }

        var root = Path.Combine(Path.GetTempPath(), "cat-scaffold-tests-" + Guid.NewGuid().ToString("N")[..8]);
        _runner = new TemplateRunner(root, TemplateRunner.PackageFeed!);

        var tool = await _runner.DotnetAsync("ef --version", Path.GetTempPath());
        if (tool.ExitCode != 0)
        {
            Assert.Ignore("The tool dotnet-ef is not installed. Run dotnet tool install --global dotnet-ef.");
        }

        await _runner.InstallAsync(TemplateRunner.PackPath!);
    }

    [OneTimeTearDown]
    public void RemoveTheFolders()
    {
        if (_runner is not null && Directory.Exists(_runner.Root))
        {
            Directory.Delete(_runner.Root, recursive: true);
        }
    }

    [Test]
    public async Task Scaffold_OfATableWithIdAndSequenceId_DerivesFromTheBaseClassAndSavesNewEntities()
    {
        var folder = await _runner.CreateServiceAsync(ServiceName, $"--Database {Database} --Approach DatabaseFirst --ExampleRequest false");
        await CreateTablesAsync(folder);

        // The scaffold needs a restored project, as a developer has after the first build.
        var restore = await _runner.DotnetAsync("restore --nologo", folder);
        Assert.That(restore.ExitCode, Is.EqualTo(0), restore.Output);

        var scaffold = await _runner.DotnetAsync(
            $"ef dbcontext scaffold \"{ConnectionStringOfTheDatabase}\" {Provider} --project {ServiceName}.Infrastructure --startup-project {ServiceName}.Api " +
            $"--context {ServiceName}DbContext --context-dir DataAccess --output-dir ../{ServiceName}.DataModels/Entities " +
            $"--namespace {ServiceName}.DataModels.Entities --context-namespace {ServiceName}.Infrastructure.DataAccess --no-onconfiguring --force",
            folder);
        Assert.That(scaffold.ExitCode, Is.EqualTo(0), scaffold.Output);

        var entity = await File.ReadAllTextAsync(Path.Combine(folder, $"{ServiceName}.DataModels", "Entities", "ExampleItem.cs"));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(entity, Does.Contain($"public partial class ExampleItem : {BaseClass}"));
            Assert.That(entity, Does.Not.Contain("public Guid Id"), "The base class has the id.");
            Assert.That(entity, Does.Not.Contain("SequenceId"), "The base class has the sequence number.");
            Assert.That(entity, Does.Contain("public string Name"));
        }

        // The tests project has no reference to the infrastructure, so the test adds it, and a test that saves two new entities.
        var testsProject = Path.Combine(folder, $"{ServiceName}.CoreService.Tests", $"{ServiceName}.CoreService.Tests.csproj");
        var infrastructure = Path.Combine(folder, $"{ServiceName}.Infrastructure", $"{ServiceName}.Infrastructure.csproj");
        var addReference = await _runner.DotnetAsync($"add \"{testsProject}\" reference \"{infrastructure}\"", folder);
        Assert.That(addReference.ExitCode, Is.EqualTo(0), addReference.Output);

        await File.WriteAllTextAsync(Path.Combine(folder, $"{ServiceName}.CoreService.Tests", "ScaffoldSaveTests.cs"), $$"""
            using Microsoft.EntityFrameworkCore;
            using {{ServiceName}}.DataModels.Entities;
            using {{ServiceName}}.Infrastructure.DataAccess;

            namespace {{ServiceName}}.CoreService.Tests;

            public class ScaffoldSaveTests
            {
                [Test]
                public async Task TwoNewEntities_AreSavedWithAnIdAndASequenceId()
                {
                    var options = new DbContextOptionsBuilder<{{ServiceName}}DbContext>()
                        .{{UseProvider}}(Environment.GetEnvironmentVariable("CAT_SCAFFOLD_CONNECTION"))
                        .Options;
                    await using var context = new {{ServiceName}}DbContext(options);
                    var first = new ExampleItem { Name = "first" };
                    var second = new ExampleItem { Name = "second" };
                    Assert.That(first.Id, Is.Not.EqualTo(Guid.Empty), "The base class sets the id.");

                    context.ExampleItems.AddRange(first, second);
                    await context.SaveChangesAsync();

                    Assert.That(first.Id, Is.Not.EqualTo(second.Id));
                    Assert.That(first.SequenceId, Is.GreaterThan(0));
                    Assert.That(second.SequenceId, Is.GreaterThan(0).And.Not.EqualTo(first.SequenceId));
                    Assert.That(await context.ExampleItems.CountAsync(), Is.EqualTo(2));
                }
            }
            """);

        var build = await _runner.DotnetAsync("build --nologo", folder);
        Assert.That(build.ExitCode, Is.EqualTo(0), build.Output);

        var test = await _runner.DotnetAsync("test --no-build --nologo", folder, ("CAT_SCAFFOLD_CONNECTION", ConnectionStringOfTheDatabase));
        Assert.That(test.ExitCode, Is.EqualTo(0), test.Output);
    }
}

[TestFixture]
public class SqlServerScaffoldTemplateTests : ScaffoldTemplateTests
{
    private readonly Fixture _fixture = new();

    protected override string Database => "SqlServer";

    protected override string Provider => "Microsoft.EntityFrameworkCore.SqlServer";

    protected override string BaseClass => "CatSqlServerEntityBase";

    protected override string UseProvider => "UseSqlServer";

    protected override string ConnectionStringOfTheDatabase => _fixture.Connection;

    protected override async Task CreateTablesAsync(string serviceFolder)
    {
        var script = await File.ReadAllTextAsync(Path.Combine(serviceFolder, $"{ServiceName}.Database", "Tables", "ExampleItem.sql"));
        await using var connection = new SqlConnection(_fixture.Connection);
        await connection.OpenAsync();

        // The SQL project runs a file in batches that GO separates.
        foreach (var batch in System.Text.RegularExpressions.Regex.Split(script, @"^\s*GO\s*$", System.Text.RegularExpressions.RegexOptions.Multiline))
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;
            await using var command = connection.CreateCommand();
            command.CommandText = batch;
            await command.ExecuteNonQueryAsync();
        }
    }

    /// <summary>Gives the test the connection string of the database that the base class of the container made.</summary>
    private sealed class Fixture : SqlServerDatabaseTests
    {
        public string Connection => ConnectionString;
    }

    [OneTimeSetUp]
    public async Task CreateTheDatabase() => await _fixture.CreateDatabase();

    [OneTimeTearDown]
    public async Task DropTheDatabase() => await _fixture.DropDatabase();
}

[TestFixture]
public class PostgreSqlScaffoldTemplateTests : ScaffoldTemplateTests
{
    private readonly Fixture _fixture = new();

    protected override string Database => "PostgreSQL";

    protected override string Provider => "Npgsql.EntityFrameworkCore.PostgreSQL";

    protected override string BaseClass => "CatPostgreSqlEntityBase";

    protected override string UseProvider => "UseNpgsql";

    protected override string ConnectionStringOfTheDatabase => _fixture.Connection;

    protected override async Task CreateTablesAsync(string serviceFolder)
    {
        var script = await File.ReadAllTextAsync(Path.Combine(serviceFolder, $"{ServiceName}.Database", "Scripts", "ExampleItem.sql"));
        await using var connection = new NpgsqlConnection(_fixture.Connection);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = script;
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>Gives the test the connection string of the database that the base class of the container made.</summary>
    private sealed class Fixture : PostgreSQLDatabaseTests
    {
        public string Connection => ConnectionString;
    }

    [OneTimeSetUp]
    public async Task CreateTheDatabase() => await _fixture.CreateDatabase();

    [OneTimeTearDown]
    public async Task DropTheDatabase() => await _fixture.DropDatabase();
}
