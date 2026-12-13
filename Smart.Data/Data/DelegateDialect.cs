namespace Smart.Data;

using System;
using System.Data.Common;

public sealed class DelegateDialect : IDialect
{
    private readonly Func<DbException, bool> isDuplicate;

    private readonly Func<DbException, bool> isForeignKeyViolation;

    private readonly Func<string, string> likeEscape;

    public DelegateDialect(
        Func<DbException, bool> isDuplicate,
        Func<DbException, bool> isForeignKeyViolation,
        Func<string, string> likeEscape)
    {
        this.isDuplicate = isDuplicate;
        this.isForeignKeyViolation = isForeignKeyViolation;
        this.likeEscape = likeEscape;
    }

    public bool IsDuplicate(DbException ex) => isDuplicate(ex);

    public bool IsForeignKeyViolation(DbException ex) => isForeignKeyViolation(ex);

    public string LikeEscape(string value) => likeEscape(value);
}
