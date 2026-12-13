partial class Build
{
    string Version = "0.1.0";

    Step SetVersion => _ => _
        .Executes(() =>
        {
            if (Git.GetCurrentTag() is { } tag)
            {
                Version = tag.TrimStart('v');
            }

            Log.Information("Version is {Version}", Version);
        });
}
