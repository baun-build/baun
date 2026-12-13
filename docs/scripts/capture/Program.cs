// Usage: CAPTURE_BUILD=<build assembly> dotnet run --project scripts/capture -- <arguments of the build>
// Runs the build in the current folder. Output that is redirected has no colors, so this gives the build a console
// that writes them as ANSI codes. The build reads its arguments from the command line, so the assembly is passed in
// an environment variable.

using System.Reflection;
using System.Text;
using Spectre.Console;

Console.OutputEncoding = Encoding.UTF8;

IAnsiConsole console = AnsiConsole.Create(new AnsiConsoleSettings
{
    Ansi = AnsiSupport.Yes,
    ColorSystem = ColorSystemSupport.TrueColor,
    Out = new AnsiConsoleOutput(Console.Out),
});
console.Profile.Width = int.Parse(Environment.GetEnvironmentVariable("CAPTURE_WIDTH") ?? "100");
console.Profile.Capabilities.Unicode = true;
AnsiConsole.Console = console;

string build = Environment.GetEnvironmentVariable("CAPTURE_BUILD") ?? throw new InvalidOperationException("Set CAPTURE_BUILD.");
MethodInfo entryPoint = Assembly.LoadFrom(build).EntryPoint!;
object? result = entryPoint.Invoke(null, entryPoint.GetParameters().Length == 0 ? null : [Environment.GetCommandLineArgs()[1..]]);

if (result is Task task)
{
    await task;
}

return Environment.ExitCode;
