partial class Build
{
    AbsolutePath PublishDirectory => ArtifactsDirectory / "publish";

    Step Zip => _ => _
        .DependsOn(Compile)
        .After(Clean)
        .Executes(() =>
        {
            DotNet.Publish(s => s
                .Project(Solution.GetProject("Greeter"))
                .Configuration(Configuration)
                .Output(PublishDirectory)
                .NoBuild());

            Assert.FileExists(PublishDirectory / "Greeter.dll");

            AbsolutePath zip = PublishDirectory.ZipTo(ArtifactsDirectory / $"greeter-{Version}.zip", overwrite: true);
            Log.Information("Created {Zip}", zip.Name);
        });
}
