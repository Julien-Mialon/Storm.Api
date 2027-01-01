using System.Collections;
using System.Collections.Immutable;

namespace Storm.Squall.SourceGenerators;

/// <summary>
/// An array compared by content, so that the incremental pipeline can tell when nothing changed.
/// </summary>
internal readonly struct EquatableArray<T>(ImmutableArray<T> items) : IEquatable<EquatableArray<T>>, IEnumerable<T>
	where T : IEquatable<T>
{
	private readonly ImmutableArray<T> _items = items;

	private ImmutableArray<T> Items => _items.IsDefault ? [] : _items;

	public int Count => Items.Length;

	public T this[int index] => Items[index];

	public bool Equals(EquatableArray<T> other) => Items.SequenceEqual(other.Items);

	public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

	public override int GetHashCode()
	{
		unchecked
		{
			int hashCode = 17;
			foreach (T item in Items)
			{
				hashCode = (hashCode * 397) ^ item.GetHashCode();
			}

			return hashCode;
		}
	}

	public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)Items).GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
