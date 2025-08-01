using System.Runtime.CompilerServices;
using System.Text;
using Core.File;

[assembly: InternalsVisibleTo("Interfacer", AllInternalsVisible = true)]

namespace Core;

internal sealed class Lexer
{
	private readonly Dictionary<CSXFile, (IEnumerable<LexElement>, string)> _fileTokenLookup = [];
	private readonly CSXFileView _view;

	public Lexer(string rootPath)
	{
		_view = new CSXFileView(rootPath);
	}

	internal IReadOnlyDictionary<CSXFile, (IEnumerable<LexElement>, string)> TokenLookup => _fileTokenLookup;

	public void LexAllFiles()
	{
		foreach(var file in _view.Files)
		{
			_fileTokenLookup.Add(file, (LexFile(file, _view.ProjectRoot, out var len), len));
		}
	}

	internal static IEnumerable<LexElement> LexFile(CSXFile file, string rootPath, out string str)
	{
		var filePath = Path.Combine(rootPath, file.RelativePath, file.File.Name);
		var content = System.IO.File.ReadAllLines(filePath);
		var elements = new List<LexElement>();
		int lineCnt = 0;
		foreach(var line in content)
		{
			++lineCnt;
			if(string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			elements.AddRange(LexLine(line.AsSpan().Trim('\t')));
			if(elements.Count > 0 && elements[^1].Token is CSXToken.NamespaceText)
			{
				--lineCnt;
				break;
			}
		}
		elements.Add(new LexElement(CSXToken.EOF, '\0', "\0"));
		str = string.Join('\n', content.Skip(lineCnt).ToArray());
		return elements;
	}
	private static IEnumerable<LexElement> LexLine(ReadOnlySpan<char> line)
	{
		var tokens = new List<LexElement>();
		var index = 0;
		while(index < line.Length)
		{
			var currChar = line[index];
			if(currChar is '#')
			{
				tokens.Add(new(CSXToken.PreProcessorDeclarativeStatement, '#', "#"));
				index++;
				continue;
			}
			if(currChar is ' ')
			{
				tokens.Add(new(CSXToken.Whitespace, ' ', " "));
				index++;
				continue;
			}
			if(currChar is '(')
			{
				tokens.Add(new(CSXToken.OpenBracket, '(', "("));
				index++;
				continue;
			}
			if(currChar is ')')
			{
				tokens.Add(new(CSXToken.CloseBracket, ')', ")"));
				index++;
				continue;
			}
			var endIdx = NextWhiteSpaceIndex(line, index);
			var text = line[index..endIdx];

			var nextCharIdx = FindNextIndexOfNonExlcudedChar(line, endIdx, ' ');
			var whiteSpaceChars = nextCharIdx - endIdx;

			index = endIdx + 1;

			if(text is "DEFINE")
			{
				tokens.Add(new(CSXToken.Define, "DEFINE", "DEFINE"));
				tokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), whiteSpaceChars));
				tokens.AddRange(LexDefine(line, index, out var isFunction));
				break;
			}
			else if(text is "namespace")
			{
				tokens.Add(new(CSXToken.Namespace, "namespace", "namespace"));
				tokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), whiteSpaceChars));
				var namespaceText = line[(endIdx + whiteSpaceChars)..].ToString();

				tokens.Add(new(CSXToken.NamespaceText, namespaceText, namespaceText));
				break;
			}
			index++;
		}
		return tokens;
	}
	private static IEnumerable<LexElement> LexDefine(ReadOnlySpan<char> line, int defineOldTextIdx, out bool isFunction)
	{
		isFunction = false;

		var idx = defineOldTextIdx;
		var endIdx = NextWhiteSpaceIndex(line, idx);
		var oldReplaceText = line[idx..endIdx].ToString();
		if(oldReplaceText is "function")
		{
			isFunction = true;
			return LexDefineFunction(line, endIdx);
		}

		var newReplaceTextStartIdx = FindNextIndexOfNonExlcudedChar(line, endIdx, ' ');
		var newReplaceTextEndIdx = NextWhiteSpaceIndex(line, newReplaceTextStartIdx);
		
		var newReplaceText = line[newReplaceTextStartIdx..newReplaceTextEndIdx].ToString();

		return [new LexElement(CSXToken.DefineOldText, oldReplaceText, oldReplaceText),
			..Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), newReplaceTextStartIdx - endIdx), 
				new LexElement(CSXToken.DefineNewText, newReplaceText, newReplaceText),
			..Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), line.Length - newReplaceTextEndIdx)];
	}
	private static IEnumerable<LexElement> LexDefineFunction(ReadOnlySpan<char> line, int functionEndIdx)
	{
		List<LexElement> returnTokens = [new(CSXToken.Function, "function", "function")];

		var functionInstanceTypeStartIdx = FindNextIndexOfNonExlcudedChar(line, functionEndIdx, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionInstanceTypeStartIdx - functionEndIdx));

		var functionInstanceTypeEndIdx = NextWhiteSpaceIndex(line, functionInstanceTypeStartIdx);
		var functionInstanceTypeText = line[functionInstanceTypeStartIdx..functionInstanceTypeEndIdx].ToString();
		returnTokens.Add(functionInstanceTypeText switch
		{
			"instance" => new(CSXToken.Instance, functionInstanceTypeText, functionInstanceTypeText),
			"static" => new(CSXToken.Static, functionInstanceTypeText, functionInstanceTypeText),
			_ => throw new Exception("Unkown instance modifier present")
		});


		var functionAccessabilityStartIdx = FindNextIndexOfNonExlcudedChar(line, functionInstanceTypeEndIdx, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionAccessabilityStartIdx - functionInstanceTypeEndIdx));

		var functionAccessabilityEndIdx = NextWhiteSpaceIndex(line, functionAccessabilityStartIdx);
		var functionAccessabilityText = line[functionAccessabilityStartIdx..functionAccessabilityEndIdx].ToString();
		returnTokens.Add(functionAccessabilityText switch
		{
			"public" => new(CSXToken.Public, functionAccessabilityText, functionAccessabilityText),
			"private" => new(CSXToken.Private, functionAccessabilityText, functionAccessabilityText),
			"internal" => new(CSXToken.Internal, functionAccessabilityText, functionAccessabilityText),
			"protected" => new(CSXToken.Protected, functionAccessabilityText, functionAccessabilityText),
			_ => throw new Exception("Unkown accessability modifier present")
		});

		var functionParametersStartIdx = FindNextIndexOfNonExlcudedChar(line, functionAccessabilityEndIdx, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionParametersStartIdx - functionAccessabilityEndIdx));

		var functionParametersEndIdx = IndexWhileTrue(line, functionParametersStartIdx, c => c != ')');
		var functionParametersText = line[functionParametersStartIdx..(functionParametersEndIdx + 1)].Trim(['(', ')', ' ']).ToString();
		returnTokens.Add(new(CSXToken.OpenBracket, '(', "("));
		returnTokens.Add(new(CSXToken.FunctionParameters, functionParametersText, functionParametersText));
		returnTokens.Add(new(CSXToken.CloseBracket, ')', ")"));

		var functionReturnDeclareIdx = line.IndexOf(':');
		var funtionReturnDelcareTypeStartIdx = FindNextIndexOfNonExlcudedChar(line, functionReturnDeclareIdx + 1, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), funtionReturnDelcareTypeStartIdx - functionReturnDeclareIdx - 1));

		var functionReturnDeclareTypeEndIdx = NextWhiteSpaceIndex(line, funtionReturnDelcareTypeStartIdx);
		var functionReturnTypeText = line[funtionReturnDelcareTypeStartIdx..functionReturnDeclareTypeEndIdx].ToString();
		returnTokens.Add(new(CSXToken.FunctionReturn, functionReturnTypeText, functionReturnTypeText));

		var functionAsignmentIdx = IndexWhileTrue(line, functionReturnDeclareTypeEndIdx, c => c != '=');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionAsignmentIdx - functionReturnDeclareTypeEndIdx));
		returnTokens.Add(new(CSXToken.FunctionBodyAsignment, '\0', "\0"));

		var functionBodyStartIdx = FindNextIndexOfNonExlcudedChar(line, functionAsignmentIdx + 1, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionBodyStartIdx - functionAsignmentIdx - 1));

		var isFatMethod = line.Count(';') > 1;

		var functionBodyEndIdx = line.LastIndexOf(';');
		var functionBodyText = line[functionBodyStartIdx..(functionBodyEndIdx + (isFatMethod ? 0 : 1))].ToString();
		returnTokens.Add(new(CSXToken.FunctionBody, functionBodyText, functionBodyText));
		returnTokens.Add(new(CSXToken.SemiColon, ';', ";"));

		var functionNameStartIdx = FindNextIndexOfNonExlcudedChar(line, functionBodyEndIdx + 1, ' ');
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), functionNameStartIdx - functionBodyEndIdx));

		var functionNameEndIdx = NextWhiteSpaceIndex(line, functionNameStartIdx);
		returnTokens.AddRange(Enumerable.Repeat(new LexElement(CSXToken.Whitespace, ' ', " "), line.Length - functionNameEndIdx));

		var functionNameText = line[functionNameStartIdx..functionNameEndIdx].Trim([' ', ';']).ToString();
		returnTokens.Add(new(CSXToken.FunctionName, functionNameText, functionNameText));

		return returnTokens;
	}
	private static int FindNextIndexOfNonExlcudedChar(ReadOnlySpan<char> line, int index, char c) => IndexWhileTrue(line, index, x => x == c);
	private static int NextWhiteSpaceIndex(ReadOnlySpan<char> line, int index) => IndexWhileTrue(line, index, x => x != ' ');
	private static int IndexWhileTrue(ReadOnlySpan<char> line, int index, Func<char, bool> match)
	{
		if(index >= line.Length)
		{
			return line.Length;
		}

		while(match(line[index]))
		{
			index++;
			if(index >= line.Length)
			{
				return index;
			}
		}
		return index;
	}
}