using System.Text;

namespace Core;

internal sealed class CSXToCS
{
	private readonly Lexer _lexer;
	private readonly string _projectRoot;

	public CSXToCS(string projectRoot)
	{
		ArgumentNullException.ThrowIfNull(projectRoot);
		_lexer = new Lexer(projectRoot);
		_projectRoot = projectRoot;
	}

	
	public string Convert()
	{
		var outputPath = _projectRoot.Trim(['\\', '/', ' ']) + "_Generated";
		if(Directory.Exists(outputPath))
		{
			Directory.Delete(outputPath, true);
		}
		var root = Directory.CreateDirectory(outputPath);

		_lexer.LexAllFiles();

		Microsoft.VisualBasic.FileIO.FileSystem.CopyDirectory(_projectRoot, outputPath);

		foreach(var lexedFile in _lexer.TokenLookup)
		{
			var subDir = root;
			if(!string.IsNullOrWhiteSpace(lexedFile.Key.RelativePath))
			{
				subDir = root.CreateSubdirectory(lexedFile.Key.RelativePath);
			}
			var path = Path.Combine(subDir.FullName, lexedFile.Key.File.Name[..^lexedFile.Key.File.Extension.Length]);
			var file = System.IO.File.Create(path + ".cs");


			var defineReplace = lexedFile.Value.Item1
				.Where(x => x.Token is CSXToken.DefineNewText or CSXToken.DefineOldText)
				.Chunk(2)
				.Select(x => (x[1].Text, x[0].Text));

			const int InstanceIdx = 1;
			const int AccessabilityIdx = 0;
			const int ParametersIdx = 2;
			const int ReturnTypeIdx = 3;
			const int MethodBodyIdx = 4;
			const int MethodNameIdx = 5;

			var functions = lexedFile.Value.Item1.Where(x => x.Token is
				CSXToken.Public or CSXToken.Private or CSXToken.Internal or CSXToken.Protected or
				CSXToken.Instance or CSXToken.Static or
				CSXToken.FunctionBody or CSXToken.FunctionName or CSXToken.FunctionParameters or CSXToken.FunctionReturn
				).Chunk(6)
				.Select(x => MapDefinedFunctionToCSharpFunction(
					new(x[InstanceIdx].Text, x[AccessabilityIdx].Text, x[ParametersIdx].Text, x[ReturnTypeIdx].Text, x[MethodBodyIdx].Text, x[MethodNameIdx].Text)));

			var content = lexedFile.Value.Item2;
			foreach(var pair in defineReplace)
			{
				content = content.Replace(pair.Item1, pair.Item2);
			}
			foreach(var function in functions)
			{
				content = content.Insert(content.LastIndexOf('}') - 1, function);
			}

			var bytes = Encoding.UTF8.GetBytes(content);
			file.Write(bytes);

			file.Dispose();

			System.IO.File.Delete(Path.Combine(subDir.FullName, lexedFile.Key.File.Name[..^lexedFile.Key.File.Extension.Length]) + ".csx");
		}

		return outputPath;
	}

	private static string MapDefinedFunctionToCSharpFunction(DefineFunctionText function) =>
		$"\n\t{function}";
}
