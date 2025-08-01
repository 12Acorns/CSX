namespace Core;

internal readonly record struct LexElement(CSXToken Token, object Value, string Text);