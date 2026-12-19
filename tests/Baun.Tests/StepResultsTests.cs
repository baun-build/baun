using Baun.CI;
using Baun.Logging;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class StepResultsTests
{
    [Fact]
    public async Task A_step_gets_the_results_of_the_steps_that_already_ended()
    {
        var build = new StepResultsBuild();

        await RunAsync(build);

        Assert.Equal(
            [("Clean", StepStatus.Succeeded), ("Optional", StepStatus.Skipped), ("Compile", StepStatus.Failed), ("Test", StepStatus.NotRun)],
            build.SeenByReport.Select(result => (result.Name, result.Status)));
        Assert.Equal("Boom", build.SeenByReport.Single(result => result.Status == StepStatus.Failed).Exception?.Message);
        Assert.All(build.SeenByReport.Where(result => result.Status != StepStatus.Failed), result => Assert.Null(result.Exception));
    }

    [Fact]
    public async Task Leaves_out_groups_that_succeed()
    {
        var build = new StepResultsGroupBuild();

        await RunAsync(build);

        Assert.Equal(["First"], build.SeenByLast.Select(result => result.Name));
    }

    [Fact]
    public async Task A_build_hook_gets_the_results_of_the_steps()
    {
        var build = new StepResultsBuild();

        await RunAsync(build);

        Assert.Equal(["Clean", "Optional", "Compile", "Test", "Report"], build.SeenByBuildFailed.Select(result => result.Name));
    }

    [Fact]
    public async Task Is_empty_outside_a_run()
    {
        await RunAsync(new StepResultsBuild());

        Assert.Empty(BaunBuild.StepResults);
    }

    private static async Task RunAsync(IBaunBuild build)
    {
        var console = new TestConsole().Width(250);
        await new BuildRunner(build, console, ParameterSources.None, CIProviderType.None).RunAsync([]);
    }
}

[Entry(nameof(Report))]
internal sealed partial class StepResultsBuild : IOnBuildFailed
{
    public IReadOnlyList<StepResult> SeenByReport { get; private set; } = [];

    public IReadOnlyList<StepResult> SeenByBuildFailed { get; private set; } = [];

    public Step Clean => _ => _
        .Executes(() => { });

    public Step Optional => _ => _
        .DependsOn(Clean)
        .OnlyWhen(() => false)
        .Executes(() => { });

    public Step Compile => _ => _
        .DependsOn(Optional)
        .Executes(() => throw new InvalidOperationException("Boom"));

    public Step Test => _ => _
        .DependsOn(Compile)
        .Executes(() => { });

    public Step Report => _ => _
        .DependsOn(Test)
        .AlwaysRuns()
        .Executes(() => SeenByReport = StepResults);

    public void OnBuildFailed() => SeenByBuildFailed = BaunBuild.StepResults;
}

[Entry(nameof(Last))]
internal sealed partial class StepResultsGroupBuild
{
    public IReadOnlyList<StepResult> SeenByLast { get; private set; } = [];

    public Step First => _ => _
        .Executes(() => { });

    public Step Group => _ => _
        .DependsOn(First);

    public Step Last => _ => _
        .DependsOn(Group)
        .Executes(() => SeenByLast = StepResults);
}
