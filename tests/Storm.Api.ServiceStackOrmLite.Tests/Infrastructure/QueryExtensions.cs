using System.Data;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using ServiceStack.OrmLite;
using Storm.Api.ServiceStackOrmLite.Tests.Entities;

namespace Storm.Api.ServiceStackOrmLite.Tests.Infrastructure;

internal static class QueryExtensions
{
	/// <summary>
	/// Runs a short query filtered by <paramref name="condition"/>, labelled with its C# text.
	/// </summary>
	public static async Task Filter(this IDbConnection connection, SqlRecorder recorder, Expression<Func<EveryType, bool>> condition, [CallerArgumentExpression(nameof(condition))] string conditionText = "")
	{
		recorder.RecordComment(conditionText);
		try
		{
			await connection.ColumnAsync<Guid>(connection.From<EveryType>().Where(condition).Select(x => x.Id));
		}
		catch (NotSupportedException exception)
		{
			recorder.RecordComment($"{nameof(NotSupportedException)}: {exception.Message}");
		}
	}
}