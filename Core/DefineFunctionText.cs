using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Core;

internal readonly record struct DefineFunctionText
{
	public DefineFunctionText(string accessabilityModifer, string instanceTypeModifier, string functionParameters,
		string functionReturn, string functionBody, string functionName)
	{
		AccessabilityModifer = string.IsNullOrWhiteSpace(accessabilityModifer) ? "internal" : accessabilityModifer;
		InstanceTypeModifier = string.IsNullOrWhiteSpace(instanceTypeModifier)
			? throw new ArgumentNullException(nameof(instanceTypeModifier), "Cannot have no specicified instance modifier") 
			: instanceTypeModifier;

		FunctionParameters = functionParameters;

		FunctionReturn = string.IsNullOrWhiteSpace(functionReturn) 
			? throw new ArgumentNullException(nameof(functionReturn), "Function must have a return type") 
			: functionReturn;

		FunctionBody = string.IsNullOrWhiteSpace(functionBody) ? "default" : functionBody;

		FunctionName = string.IsNullOrWhiteSpace(functionName) ? throw new ArgumentNullException(nameof(functionName), "Function must have a name") : functionName;
	}

	public readonly string AccessabilityModifer { get; }
	public readonly string InstanceTypeModifier { get; }
	public readonly string FunctionParameters { get; }
	public readonly string FunctionReturn { get; }
	public readonly string FunctionBody { get; }
	public readonly string FunctionName { get; }

	public override string ToString() =>
		$"{AccessabilityModifer} {InstanceTypeModifier.Replace("instance", "")} {FunctionReturn} {FunctionName}({FunctionParameters}) {(FunctionBody[0] is '{' ? "" : "=>")} {FunctionBody}";
}
