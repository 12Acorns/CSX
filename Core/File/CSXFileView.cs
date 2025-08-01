namespace Core.File;

internal sealed class CSXFileView
{
	private readonly CSXFile[] _files;

	public CSXFileView(string projectPath)
	{
		ProjectRoot = projectPath;
		_files = FileReader.ReadFiles(projectPath);
	}

	public string ProjectRoot { get; }
	public ReadOnlySpan<CSXFile> Files => _files;
}
