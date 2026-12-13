partial class Build
{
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
