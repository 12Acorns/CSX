namespace Core;

internal enum CSXToken
{
	EOF,
	Whitespace,

	Namespace,
	NamespaceText,

	PreProcessorDeclarativeStatement,
	Define,
	DefineOldText,
	DefineNewText,

	Function,
	FunctionBody,
	FunctionParameters,
	FunctionReturn,
	FunctionBodyAsignment,
	FunctionName,
	Static,
	Instance,
	Public,
	Private,
	Internal,
	Protected,

	OpenBracket,
	CloseBracket,
	CurveOpenBracket,
	CurveCloseBracket,
	SemiColon,
}