[Module(Prefix = "Changelog")]
public partial class ChangelogSteps
{
    [Parameter("Path of the changelog")]
    public AbsolutePath File = BaunBuild.RootDirectory / "CHANGELOG.md";

    public Step Validate => _ => _
        .Executes(() =>
        {
            Assert.FileExists(File);
            Assert.True(Changelog.IsValid(File), $"{File.Name} isn't a valid changelog");
            Log.Information("{File} is valid", File.Name);
        });

    public Step Format => _ => _
        .Executes(() =>
        {
            Changelog.Format(File);
            Log.Information("Formatted {File}", File.Name);
        });
}
