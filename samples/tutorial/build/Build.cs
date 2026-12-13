[Entry(nameof(Test))]
[Uses<ChangelogSteps>]
partial class Build
{
    AbsolutePath ArtifactsDirectory => RootDirectory / "artifacts";

    Step Clean => _ => _
        .Before(Restore)
        .Executes(() =>
        {
            ArtifactsDirectory.CreateOrCleanDirectory();
            DotNet.Clean(s => s.Solution(Solution).Configuration(Configuration));
        });

    Step Restore => _ => _
        .Executes(() =>
        {
            DotNet.Restore(s => s.Solution(Solution));
        });

    Step Compile => _ => _
        .DependsOn(Restore, SetVersion)
        .Executes(() =>
        {
            DotNet.Build(s => s
                .Solution(Solution)
                .Configuration(Configuration)
                .NoRestore()
                .Version(Version));
        });

    Step Test => _ => _
        .DependsOn(Compile)
        .Executes(ct =>
        {
            DotNet.Test(s => s.Solution(Solution).Configuration(Configuration).NoBuild(), ct);
        });

    Step Pack => _ => _
        .DependsOn(Compile, Test)
        .Executes(() =>
        {
            DotNet.Pack(s => s
                .Solution(Solution)
                .Configuration(Configuration)
                .Output(ArtifactsDirectory)
                .NoBuild()
                .Version(Version));
        });

    Step Ci => _ => _
        .DependsOn(Lint, Pack, Zip);
}
