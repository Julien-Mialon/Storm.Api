using System.Globalization;

namespace Storm.Squall.Dialects;

internal static class DatabaseValueConverter
{
	public static T Convert<T>(object value) where T : notnull
		=> value is T typed ? typed : (T)Convert(value, typeof(T));

	private static object Convert(object value, Type type)
	{
		if (type.IsEnum)
		{
			return value is string name
				? Enum.Parse(type, name)
				: Enum.ToObject(type, System.Convert.ToInt64(value, CultureInfo.InvariantCulture));
		}

		if (type == typeof(Guid))
		{
			return value is byte[] bytes ? new Guid(bytes) : Guid.Parse(ToText(value), CultureInfo.InvariantCulture);
		}

		if (type == typeof(DateTime))
		{
			return ToDateTime(value);
		}

		if (type == typeof(DateOnly))
		{
			return DateOnly.FromDateTime(ToDateTime(value));
		}

		if (type == typeof(DateTimeOffset))
		{
			return value switch
			{
				// Npgsql returns local dates when its legacy timestamp switch is on, which ServiceStack.OrmLite does.
				DateTime { Kind: DateTimeKind.Local } date => new DateTimeOffset(date),
				DateTime date => new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Utc)),
				_ => ParseDateTimeOffset(ToText(value)),
			};
		}

		if (type == typeof(TimeSpan))
		{
			return ToTimeSpan(value);
		}

		if (type == typeof(TimeOnly))
		{
			return TimeOnly.FromTimeSpan(ToTimeSpan(value));
		}

		return System.Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// Storm.Squall writes ISO dates. On MySQL, ServiceStack.OrmLite wrote them in the format of the current culture, where day and month can be swapped.
	/// </summary>
	private static DateTimeOffset ParseDateTimeOffset(string text)
	{
		bool isIso = text.Length > 4 && text[4] == '-';
		return DateTimeOffset.Parse(text, isIso ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture, DateTimeStyles.AssumeUniversal);
	}

	private static DateTime ToDateTime(object value) => value switch
	{
		DateTime date => date,
		DateOnly date => date.ToDateTime(TimeOnly.MinValue),
		DateTimeOffset date => date.UtcDateTime,
		// A "Z" suffix must not shift the value to local time.
		_ => DateTime.Parse(ToText(value), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal),
	};

	private static TimeSpan ToTimeSpan(object value) => value switch
	{
		TimeSpan time => time,
		TimeOnly time => time.ToTimeSpan(),
		string text => TimeSpan.Parse(text, CultureInfo.InvariantCulture),
		_ => TimeSpan.FromTicks(System.Convert.ToInt64(value, CultureInfo.InvariantCulture)),
	};

	private static string ToText(object value) => System.Convert.ToString(value, CultureInfo.InvariantCulture)!;
}
