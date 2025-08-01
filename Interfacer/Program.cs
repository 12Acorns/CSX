using System.Diagnostics;
using Core;

if(args.Length != 1)
{
	return;
}

var path = new CSXToCS(args[0].Trim(' ', '\"')).Convert();

var tmp = Path.Combine(path, $"{Guid.NewGuid()}_tmp.bat");

var runString = $"dotnet run --project {path}";

File.WriteAllText(tmp, runString);
var startInfo = new ProcessStartInfo(tmp)
{
	CreateNoWindow = false,
	UseShellExecute = false,
	RedirectStandardOutput = false,
	WorkingDirectory = path
};

using var proc = Process.Start(startInfo);
proc?.WaitForExit();

File.Delete(tmp);
