[Entry(nameof(Test))]
[Uses<ChangelogSteps>]
partial class Build : IConfigureBuild, IOnBuildFailed
{
    [Parameter("Solution to build")]
    readonly Solution Solution;

    [Parameter("Configuration to build")]
    readonly Configuration Configuration = Configuration.Release;

    [Parameter("Names to greet")]
    readonly string[] Names = ["World"];

    [Parameter("API key for pushing packages to NuGet", Name = "nuget-api-key")]
    readonly string? NuGetApiKey;

    AbsolutePath ArtifactsDirectory => RootDirectory / "artifacts";

    AbsolutePath PublishDirectory => ArtifactsDirectory / "publish";

    string Version = "0.1.0";

    public void Configure(BaunConfiguration config) => config
        .Logging(logging => logging
            .MinimumLevel(LogLevel.Information));

    public Task OnBuildFailedAsync()
    {
        Log.Information("Run the build again with --verbosity debug to see the output of every tool");
        return Task.CompletedTask;
    }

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

    Step SetVersion => _ => _
        .Executes(() =>
        {
            if (Git.GetCurrentTag() is { } tag)
            {
                Version = tag.TrimStart('v');
            }

            Log.Information("Version is {Version}", Version);
        });

    Step Lint => _ => _
        .ProceedAfterFailure()
        .Executes(() =>
        {
            DotNet.Command(s => s.WithArguments("format", Solution, "--verify-no-changes"));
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

    Step Greet => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            DotNet.Run(s => s
                .Project(Solution.GetProject("Greeter"))
                .Configuration(Configuration)
                .NoBuild()
                .WithLogger(new GreetingLogger())
                .ApplicationArguments(Names));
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

    Step Ci => _ => _
        .DependsOn(Lint, Pack, Zip);

    Step Push => _ => _
        .DependsOn(Pack)
        .OnlyWhen(() => IsCIBuild)
        .Requires(() => NuGetApiKey)
        .Executes(() =>
        {
            foreach (AbsolutePath package in ArtifactsDirectory.GlobFiles("*.nupkg"))
            {
                DotNet.NuGetPush(package, s => s
                    .ApiKey(NuGetApiKey!)
                    .Source("https://api.nuget.org/v3/index.json")
                    .SkipDuplicate());
            }
        });

    Step Release => _ => _
        .DependsOn(ChangelogSteps.Validate, Zip)
        .OnlyWhen(() => GitHubActions.Tag is not null)
        .Executes(() =>
        {
            string tag = GitHubActions.Tag!;
            string notes = Changelog.Read().GetReleaseNotes(tag.TrimStart('v'));

            var release = new GitHubRelease { Tag = tag, Notes = notes }
                .AddAssets(ArtifactsDirectory.GlobFiles("*.zip"));

            GitHubReleases.CreateOrUpdate(release);

            GitHubActions.SetOutput("release-url", release.Url!.ToString());
            GitHubActions.AppendStepSummary($"Released [{tag}]({release.Url})");
        });
}
