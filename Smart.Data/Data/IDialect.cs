namespace Smart.Data;

using System.Data.Common;

public interface IDialect
{
    bool IsDuplicate(DbException ex);

    bool IsForeignKeyViolation(DbException ex);

    string LikeEscape(string value);
}
