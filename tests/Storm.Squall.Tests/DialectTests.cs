using System.Globalization;
using NpgsqlTypes;
using Npgsql;
using Storm.Squall.Dialects;
using Storm.Squall.Tests.Models;
using Xunit;

namespace Storm.Squall.Tests;

public class DialectTests
{
	[Theory]
	[InlineData("Email", "email")]
	[InlineData("LoginCount", "login_count")]
	[InlineData("HTMLUrl2", "html_url2")]
	[InlineData("ABTest", "ab_test")]
	[InlineData("IOStatus", "io_status")]
	[InlineData("OAuth2Token", "o_auth2_token")]
	[InlineData("UserID", "user_i_d")]
	[InlineData("IsHTML", "is_h_t_m_l")]
	[InlineData("Some_Mixed", "some__mixed")]
	[InlineData("already_snake", "already_snake")]
	[InlineData("X1Y", "x1_y")]
	[InlineData("A", "a")]
	[InlineData("URL", "url")]
	[InlineData("SHA256Hash", "sh_a256_hash")]
	[InlineData("IPv4Address", "i_pv4_address")]
	[InlineData("_Leading", "__leading")]
	public void Snake_case_matches_ServiceStack(string name, string expected) => Assert.Equal(expected, PostgreSqlDialect.ToSnakeCase(name));

	[Theory]
	[InlineData("fr-FR", "03/02/2026 04:05:06 +02:00")]
	[InlineData("de-DE", "03.02.2026 04:05:06 +02:00")]
	[InlineData("en-US", "2/3/2026 4:05:06 AM +02:00")]
	[InlineData("fr-FR", "2026-02-03T02:05:06.0000000+00:00")]
	public void Dates_written_by_ServiceStack_on_MySql_are_read_in_the_current_culture(string culture, string text)
	{
		CultureInfo previousCulture = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
		try
		{
			Assert.Equal(new DateTimeOffset(2026, 2, 3, 4, 5, 6, TimeSpan.FromHours(2)), DatabaseValueConverter.Convert<DateTimeOffset>(text));
		}
		finally
		{
			CultureInfo.CurrentCulture = previousCulture;
		}
	}

	[Theory]
	[InlineData(typeof(string), NpgsqlDbType.Text)]
	[InlineData(typeof(int?), NpgsqlDbType.Integer)]
	[InlineData(typeof(Guid?), NpgsqlDbType.Uuid)]
	[InlineData(typeof(DateTime?), NpgsqlDbType.Timestamp)]
	[InlineData(typeof(DateTimeOffset?), NpgsqlDbType.TimestampTz)]
	[InlineData(typeof(byte[]), NpgsqlDbType.Bytea)]
	[InlineData(typeof(OrderStatus?), NpgsqlDbType.Text)]
	[InlineData(typeof(Permissions?), NpgsqlDbType.Integer)]
	public void Null_parameters_have_a_type_on_PostgreSql(Type type, NpgsqlDbType expected)
	{
		NpgsqlParameter parameter = new() { Value = DBNull.Value };

		SqlDialect.For(SqlEngine.PostgreSql).Configure(parameter, type);

		Assert.Equal(expected, parameter.NpgsqlDbType);
	}

	[Theory]
	[InlineData(SqlEngine.Sqlite, "a\"b", "\"a\"\"b\"")]
	[InlineData(SqlEngine.MySql, "a`b", "`a``b`")]
	[InlineData(SqlEngine.PostgreSql, "a\"b", "\"a\"\"b\"")]
	[InlineData(SqlEngine.SqlServer, "a]b", "[a]]b]")]
	public void Identifiers_are_escaped(SqlEngine engine, string identifier, string expected) => Assert.Equal(expected, SqlDialect.For(engine).Quote(identifier));
}
