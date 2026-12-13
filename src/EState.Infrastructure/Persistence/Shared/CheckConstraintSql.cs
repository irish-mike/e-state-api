namespace EState.Infrastructure.Persistence.Shared;

internal static class CheckConstraintSql
{
	public static string In(string column, IReadOnlyCollection<string> values)
	{
		var literals = values.Select(value => "'" + value.Replace("'", "''") + "'");
		return $"{column} IN ({string.Join(", ", literals)})";
	}
}
