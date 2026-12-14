using System.Data;
using Cat.Dapper.Abstractions;

namespace Cat.Dapper.Tests;

[TestFixture]
public class CatDbSessionTransactionTests
{
    private FakeDbConnectionFactory _factory = null!;
    private CatDbSession _session = null!;
    private FakeDbConnection _connection = null!;
    private FakeDbTransaction _transaction = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new FakeDbConnectionFactory();
        _session = new CatDbSession(_factory);
        _connection = new FakeDbConnection();
        _connection.Open();
        _transaction = new FakeDbTransaction(_connection, IsolationLevel.ReadCommitted);
    }

    [TearDown]
    public void TearDown()
    {
        _session.Dispose();
        _transaction.Dispose();
        _connection.Dispose();
    }

    [Test]
    public async Task UseTransaction_TheSessionRunsOnTheConnectionOfTheTransaction()
    {
        using var handover = _session.UseTransaction(_transaction);

        var connection = await _session.GetConnectionAsync();

        Assert.Multiple(() =>
        {
            Assert.That(connection, Is.SameAs(_connection));
            Assert.That(_session.Transaction, Is.SameAs(_transaction));
            Assert.That(_factory.Created, Is.Empty);
        });
    }

    [Test]
    public async Task UseTransaction_AfterAQuery_ClosesTheOwnConnection_AndOpensItAgainAfterTheRelease()
    {
        var own = await _session.GetConnectionAsync();

        using (_session.UseTransaction(_transaction))
        {
            Assert.That(own.State, Is.EqualTo(ConnectionState.Closed));
        }

        var after = await _session.GetConnectionAsync();
        Assert.Multiple(() =>
        {
            Assert.That(after, Is.SameAs(own));
            Assert.That(after.State, Is.EqualTo(ConnectionState.Open));
            Assert.That(_session.Transaction, Is.Null);
        });
    }

    [Test]
    public async Task UseTransaction_WhileAnOwnTransactionRuns_Throws()
    {
        var own = await _session.BeginTransactionAsync();

        Assert.That(() => _session.UseTransaction(_transaction), Throws.InvalidOperationException);
        Assert.That(_session.Transaction, Is.SameAs(own));
    }

    [Test]
    public async Task UseTransaction_AfterAnOwnTransactionThatIsCommitted_Works()
    {
        var own = await _session.BeginTransactionAsync();
        own.Commit();

        using var handover = _session.UseTransaction(_transaction);

        Assert.That(_session.Transaction, Is.SameAs(_transaction));
    }

    [Test]
    public void UseTransaction_Twice_Throws()
    {
        using var handover = _session.UseTransaction(_transaction);

        Assert.That(() => _session.UseTransaction(_transaction), Throws.InvalidOperationException);
    }

    [Test]
    public void UseTransaction_ATransactionThatIsCommitted_Throws()
    {
        _transaction.Commit();

        Assert.That(() => _session.UseTransaction(_transaction), Throws.ArgumentException);
    }

    [Test]
    public void BeginTransactionAsync_OnABorrowedTransaction_Throws_AlsoAfterItsCommit()
    {
        using var handover = _session.UseTransaction(_transaction);
        _transaction.Commit();

        Assert.That(async () => await _session.BeginTransactionAsync(), Throws.InvalidOperationException);
    }

    [Test]
    public void Dispose_WhileBorrowed_LeavesTheTransactionAndItsConnectionAlone()
    {
        _session.UseTransaction(_transaction);

        _session.Dispose();

        Assert.Multiple(() =>
        {
            Assert.That(_transaction.Committed, Is.False);
            Assert.That(_transaction.RolledBack, Is.False);
            Assert.That(_connection.IsDisposed, Is.False);
            Assert.That(_connection.State, Is.EqualTo(ConnectionState.Open));
        });
    }

    [Test]
    public void Handover_DisposedTwice_DoesNotReleaseALaterTransaction()
    {
        var first = _session.UseTransaction(_transaction);
        first.Dispose();
        using var second = _session.UseTransaction(_transaction);

        first.Dispose();

        Assert.That(_session.Transaction, Is.SameAs(_transaction));
    }

    [Test]
    public void UseTransaction_OnASessionThatCannotTakeOneOver_Throws()
    {
        Assert.That(() => new PlainSession().UseTransaction(_transaction),
            Throws.InvalidOperationException.With.Message.Contains(nameof(ICatDbTransactionReceiver)));
    }

    private sealed class PlainSession : ICatDbSession
    {
        public System.Data.Common.DbTransaction? Transaction => null;

        public Task<System.Data.Common.DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<System.Data.Common.DbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.Unspecified,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }
}
