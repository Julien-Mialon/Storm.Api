namespace Storm.Squall;

/// <summary>
/// SQL text and parameters, as sent to the database.
/// </summary>
public sealed record SqlStatement(string Text, IReadOnlyList<SqlStatementParameter> Parameters);

/// <param name="Name">Name in the text, such as <c>@p0</c>.</param>
/// <param name="Value">Value after conversion for the engine.</param>
/// <param name="Type">.NET type of the value before conversion.</param>
public readonly record struct SqlStatementParameter(string Name, object? Value, Type Type);
