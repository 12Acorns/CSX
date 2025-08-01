namespace Core;

internal readonly record struct DefineReplaceText
{
	public DefineReplaceText(string old, string @new)
	{
		OldReplaceText = old;
		NewReplaceText = @new;
	}

	public readonly string OldReplaceText { get; } 
	public readonly string NewReplaceText { get; }
}
