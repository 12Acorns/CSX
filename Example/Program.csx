# DEFINE static global
# DEFINE void empty
# DEFINE ( open_brace
# DEFINE ) close_brace
# DEFINE { open_curve_bracket
# DEFINE } close_curve_bracket
# DEFINE ; semicolon
# DEFINE function instance private (int a, int b): int = a*b; DOMATHINSTANCE
# DEFINE function static private (int a, int b): int = a*b; MoreMath
# DEFINE function static private (): void = { int age = MoreMath(5, 4); string a = $"hai, my age is: {age}"; Console.WriteLine(a); }; WRITESTUFF
# DEFINE using let
# DEFINE System computer
# DEFINE ; be_known

namespace CSV.Example;

let computer be_known

internal class Program
open_curve_bracket
	global empty Main open_brace close_brace
	open_curve_bracket
		Console.WriteLine open_brace MoreMath(5, 4) close_brace semicolon
		WRITESTUFF() semicolon
		SoWeCPPNowHuh.Print();
	close_curve_bracket
close_curve_bracket