using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Core.File;

internal sealed class IgnoreCaseSpanComparer : IEqualityComparer<string>, IAlternateEqualityComparer<ReadOnlySpan<char>, string>
{
	private static readonly CompareInfo _comparer = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);

	public static readonly IgnoreCaseSpanComparer Instance = new();

	public string Create(ReadOnlySpan<char> alternate)
	{
		throw new NotImplementedException();
	}

	public bool Equals(ReadOnlySpan<char> alternate, string other) =>
		alternate.CompareTo(other, StringComparison.InvariantCultureIgnoreCase) == 0;

	public int GetHashCode(ReadOnlySpan<char> alternate) =>
		_comparer.GetHashCode(alternate, CompareOptions.IgnoreCase);

	public bool Equals(string? x, string? y) =>
		x?.Equals(y, StringComparison.InvariantCultureIgnoreCase) ?? false;

	public int GetHashCode([DisallowNull] string obj) =>
		_comparer.GetHashCode(obj, CompareOptions.IgnoreCase);
}
