namespace Storm.Squall.Metadata;

/// <param name="Value">The name as written in code.</param>
/// <param name="IsExplicit">Whether an attribute set it. Explicit names skip the engine's naming convention.</param>
public readonly record struct SqlName(string Value, bool IsExplicit = false);
