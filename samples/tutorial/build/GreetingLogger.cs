// Writes what the app prints as Information messages, so they show without --verbosity debug.
class GreetingLogger : ToolLogger
{
    protected override LogLevel GetLevel(ToolOutputLine line) =>
        line.Stream == ToolStream.StandardOutput ? LogLevel.Information : base.GetLevel(line);
}
