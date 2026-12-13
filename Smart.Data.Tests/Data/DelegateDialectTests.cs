namespace Smart.Data;

using Smart.Data.Mocks;

public sealed class DelegateDialectTests
{
    [Fact]
    public void IsDuplicateUsesDuplicateDelegate()
    {
        var dialect = new DelegateDialect(static _ => true, static _ => false, static x => x);

        Assert.True(dialect.IsDuplicate(new TestDbException()));
    }

    [Fact]
    public void IsForeignKeyViolationUsesForeignKeyViolationDelegate()
    {
        var dialect = new DelegateDialect(static _ => false, static _ => true, static x => x);

        Assert.True(dialect.IsForeignKeyViolation(new TestDbException()));
    }
}
