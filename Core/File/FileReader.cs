namespace Core.File;

internal static class FileReader
{
	private static readonly HashSet<string> _pathBlacklist = new(IgnoreCaseSpanComparer.Instance)
	{
		"debug",
		"bin",
		"obj"
	};

	public static CSXFile[] ReadFiles(string path, string? rootPath = null)
	{
		rootPath ??= path;
		var lookup = _pathBlacklist.GetAlternateLookup<ReadOnlySpan<char>>();
		foreach(var directory in Directory.EnumerateDirectories(path).Where(x =>
		{
			var localPath = x.AsSpan()[rootPath.Length..];
			var splits = localPath.Split(['\\', '/']);
			// want only first split
			foreach(var split in splits)
			{
				var segment = localPath[(split.Start.Value + 1)..split.End.Value];
				return !lookup.Contains(segment);
			}
			return true;
		}))
		{
			ReadFiles(directory, rootPath);
		}
		return Directory.EnumerateFiles(path)
			.Select(static x => new FileInfo(x))
			.Where(static x => x.Extension.Equals(".csx", StringComparison.OrdinalIgnoreCase))
			.Select(x => new CSXFile(x, path[rootPath.Length..])).ToArray();
	}
}
