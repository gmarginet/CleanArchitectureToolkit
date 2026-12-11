using Dapper;

namespace Cat.Dapper.Tests;

[TestFixture]
public class BulkPlanTests
{
    private sealed class Order
    {
        public int Id { get; set; }

        public string? CustomerName { get; set; }

        public int Total { get; set; }
    }

    // A custom type map stays on its class, so the test with one has a class of its own.
    private sealed class MappedOrder
    {
        public string? CustomerName { get; set; }
    }

    private sealed class Row
    {
        public int Id { get; set; }

        public int Version { get; }

        public string Name { get; private set; } = "";
    }

    private bool _underscores;

    [SetUp]
    public void SetUp() => _underscores = DefaultTypeMap.MatchNamesWithUnderscores;

    [TearDown]
    public void TearDown()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = _underscores;
    }

    private static BulkTarget Target(params TableColumn[] columns) => new("t", columns);

    private static BulkTarget Orders(string customerName = "CustomerName") =>
        Target(new TableColumn("Id", true), new TableColumn(customerName), new TableColumn("Total"));

    private static void NoCheck(string column)
    {
    }

    private static IEnumerable<string> Insert<T>(BulkTarget target, params string[] names) =>
        BulkPlan.Insert(typeof(T), names.Length == 0 ? null : names, target, NoCheck).Select(c => c.Name);

    [Test]
    public void Insert_GivesTheNamesOfTheTable_AndLeavesOutAColumnThatTheDatabaseFills()
    {
        var target = Target(new TableColumn("ID", true), new TableColumn("customername"), new TableColumn("TOTAL"));

        Assert.That(Insert<Order>(target), Is.EqualTo(new[] { "customername", "TOTAL" }));
    }

    [Test]
    public void Insert_FollowsMatchNamesWithUnderscores()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        Assert.That(Insert<Order>(Orders("customer_name")), Is.EqualTo(new[] { "customer_name", "Total" }));
    }

    [Test]
    public void Insert_FollowsACustomTypeMap()
    {
        SqlMapper.SetTypeMap(typeof(MappedOrder), new CustomPropertyTypeMap(typeof(MappedOrder),
            (type, column) => column == "buyer" ? type.GetProperty("CustomerName")! : null!));

        Assert.That(Insert<MappedOrder>(Orders("buyer")), Is.EqualTo(new[] { "buyer" }));
    }

    [Test]
    public void Insert_MatchesAPropertyWithoutASetterByName()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        var rows = new { Id = 1, CustomerName = "a" };

        var columns = BulkPlan.Insert(rows.GetType(), null, Orders("customer_name"), NoCheck);

        Assert.That(columns.Select(c => c.Name), Is.EqualTo(new[] { "customer_name" }));
    }

    [Test]
    public void Insert_MapsAPropertyWithoutAPublicSetterAndOneWithoutASetter()
    {
        var target = Target(new TableColumn("Id"), new TableColumn("version"), new TableColumn("name"));

        Assert.That(Insert<Row>(target), Is.EqualTo(new[] { "Id", "version", "name" }));
    }

    [Test]
    public void Insert_PropertyWithoutAColumn_Throws()
    {
        Assert.That(() => Insert<Order>(Target(new TableColumn("Id"), new TableColumn("Total"))),
            Throws.ArgumentException.With.Message.Contains("CustomerName"));
    }

    [Test]
    public void Insert_ColumnListTakesColumnNamesAndPropertyNames_AndLeavesOutOtherProperties()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        Assert.Multiple(() =>
        {
            Assert.That(Insert<Order>(Orders("customer_name"), "TOTAL", "customer_name"), Is.EqualTo(new[] { "Total", "customer_name" }));
            Assert.That(Insert<Order>(Orders("customer_name"), "CustomerName"), Is.EqualTo(new[] { "customer_name" }));
        });
    }

    [Test]
    public void Insert_BadColumnList_Throws()
    {
        Assert.Multiple(() =>
        {
            Assert.That(() => Insert<Order>(Orders(), "Nope"), Throws.ArgumentException);
            Assert.That(() => Insert<Order>(Orders(), "Total", "total"), Throws.ArgumentException.With.Message.Contains("twice"));
            Assert.That(() => Insert<Order>(Orders(), "Id"), Throws.ArgumentException.With.Message.Contains("no column to write"));
        });
    }

    [Test]
    public void Plan_UpdatesEveryColumnThatIsNotAKeyAndNotFilled()
    {
        var target = Target(new TableColumn("Id"), new TableColumn("CustomerName", true), new TableColumn("Total"));

        var plan = BulkPlan.Plan(typeof(Order), new[] { "id" }, null, false, target, NoCheck);

        Assert.Multiple(() =>
        {
            Assert.That(plan.KeyNames, Is.EqualTo(new[] { "Id" }));
            Assert.That(plan.UpdateNames, Is.EqualTo(new[] { "Total" }));
        });
    }

    [Test]
    public void Plan_KeyInTheUpdateColumns_OrNothingToUpdate_Throws()
    {
        Assert.Multiple(() =>
        {
            Assert.That(() => BulkPlan.Plan(typeof(Order), new[] { "Id" }, new[] { "Id" }, false, Orders(), NoCheck),
                Throws.ArgumentException);
            Assert.That(() => BulkPlan.Plan(typeof(Order), new[] { "Id", "CustomerName", "Total" }, null, false, Orders(), NoCheck),
                Throws.ArgumentException);
        });
    }

    [Test]
    public void ValueColumn_UsesTheNameOfTheTable()
    {
        Assert.Multiple(() =>
        {
            Assert.That(BulkPlan.ValueColumn<int>("ID", Orders()).Name, Is.EqualTo("Id"));
            Assert.That(() => BulkPlan.ValueColumn<int>("Nope", Orders()), Throws.ArgumentException);
        });
    }

    [Test]
    public void Find_AnExactNameWins_AndTwoNamesThatOnlyDifferInCaseNeedTheExactCase()
    {
        var target = Target(new TableColumn("a"), new TableColumn("A"));

        Assert.Multiple(() =>
        {
            Assert.That(target.Find("A")!.Name, Is.EqualTo("A"));
            Assert.That(target.Find("b"), Is.Null);
            Assert.That(() => Target(new TableColumn("ab"), new TableColumn("Ab")).Find("AB"), Throws.ArgumentException);
        });
    }
}
