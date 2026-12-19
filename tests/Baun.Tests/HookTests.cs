using Baun.CI;
using Spectre.Console.Testing;

namespace Baun.Tests;

public class HookTests
{
    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Runs_the_hooks_of_a_successful_build_in_order(string form)
    {
        var build = CreateBuild(form);

        var result = await RunAsync(build);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(
        [
            "BuildCreated",
            "BuildInitialized",
            "StepStarted First",
            "Execute First",
            "StepSucceeded First",
            "StepCompleted First",
            "StepStarted Last",
            "Execute Last",
            "StepSucceeded Last",
            "StepCompleted Last",
            "BuildSucceeded",
            "BuildCompleted"
        ], build.Calls);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Runs_the_failure_hooks_when_a_step_fails(string form)
    {
        var build = CreateBuild(form, failingStep: "First");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(
        [
            "BuildCreated",
            "BuildInitialized",
            "StepStarted First",
            "Execute First",
            "StepFailed First Boom",
            "StepCompleted First",
            "BuildFailed",
            "BuildCompleted"
        ], build.Calls);
        Assert.Contains("Build failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Runs_only_the_created_hook_for_help(string form)
    {
        var build = CreateBuild(form);

        var result = await RunAsync(build, "--help");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["BuildCreated"], build.Calls);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Runs_only_the_created_hook_for_the_plan(string form)
    {
        var build = CreateBuild(form);
        var folder = (AbsolutePath)Directory.CreateTempSubdirectory("baun-hook-tests-").FullName;

        try
        {
            var exitCode = await new BuildRunner(build, new TestConsole(), ParameterSources.None, CIProviderType.None, _ => true, folder)
                .RunAsync(["--plan"], TestContext.Current.CancellationToken);

            Assert.Equal(0, exitCode);
            Assert.Equal(["BuildCreated"], build.Calls);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Runs_only_the_created_hook_when_the_build_cant_start(string form)
    {
        var build = CreateBuild(form);

        var result = await RunAsync(build, "Unknown");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["BuildCreated"], build.Calls);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_without_running_steps_when_the_created_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "BuildCreated");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["BuildCreated"], build.Calls);
        Assert.Contains($"Hook OnBuildCreated{Suffix(form)} failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_without_running_steps_when_the_initialized_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "BuildInitialized");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["BuildCreated", "BuildInitialized", "BuildFailed", "BuildCompleted"], build.Calls);
        Assert.Contains($"Hook OnBuildInitialized{Suffix(form)} failed", result.Output);
        Assert.Matches(@"First\s+Not run", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_the_step_when_the_started_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "StepStarted");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(
        [
            "BuildCreated",
            "BuildInitialized",
            "StepStarted First",
            "StepFailed First Hook StepStarted",
            "StepCompleted First",
            "BuildFailed",
            "BuildCompleted"
        ], build.Calls);
        Assert.Matches(@"First\s+Failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_the_step_when_the_succeeded_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "StepSucceeded");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("StepFailed First Hook StepSucceeded", build.Calls);
        Assert.Matches(@"First\s+Failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_the_build_when_the_succeeded_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "BuildSucceeded");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(["BuildSucceeded", "BuildCompleted"], build.Calls[^2..]);
        Assert.DoesNotContain("BuildFailed", build.Calls);
        Assert.Contains($"Hook OnBuildSucceeded{Suffix(form)} failed", result.Output);
        Assert.Contains("Build failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Fails_the_build_when_the_completed_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "BuildCompleted");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.Contains($"Hook OnBuildCompleted{Suffix(form)} failed", result.Output);
        Assert.Contains("Build failed", result.Output);
    }

    [Theory]
    [InlineData("Sync")]
    [InlineData("Async")]
    public async Task Skips_the_remaining_steps_when_the_step_completed_hook_throws(string form)
    {
        var build = CreateBuild(form, failingHook: "StepCompleted");

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.DoesNotContain("Execute Last", build.Calls);
        Assert.Contains($"Hook OnStepCompleted{Suffix(form)} failed", result.Output);
        Assert.Matches(@"First\s+Succeeded", result.Output);
        Assert.Matches(@"Last\s+Not run", result.Output);
    }

    [Fact]
    public async Task Runs_only_the_hooks_a_build_implements()
    {
        var build = new BuildFailedHookBuild();

        var result = await RunAsync(build);

        Assert.Equal(1, result.ExitCode);
        Assert.True(build.Failed);
    }

    [Fact]
    public async Task Runs_the_sync_hook_before_the_async_hook_of_the_same_class()
    {
        var build = new BothFormsHookBuild();

        var result = await RunAsync(build);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Sync Compile", "Async Compile"], build.Calls);
    }

    [Fact]
    public async Task Runs_the_hook_of_the_build_before_the_other_form_on_a_module()
    {
        var build = new ModuleHookBuild();

        var result = await RunAsync(build);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Build Compile", "Module Compile"], build.Calls);
    }

    /// <summary>
    /// Creates a build that implements every hook in the sync or the async form.
    /// </summary>
    private static IHookRecorder CreateBuild(string form, string? failingStep = null, string? failingHook = null) => form switch
    {
        "Sync" => new SyncHookBuild { FailingStep = failingStep, FailingHook = failingHook },
        "Async" => new HookBuild { FailingStep = failingStep, FailingHook = failingHook },
        _ => throw new ArgumentOutOfRangeException(nameof(form), form, null)
    };

    private static string Suffix(string form) => form == "Async" ? "Async" : string.Empty;

    private static async Task<(int ExitCode, string Output)> RunAsync(IBaunBuild build, params string[] arguments)
    {
        var console = new TestConsole().Width(250);

        var exitCode = await new BuildRunner(build, console, ParameterSources.None, CIProviderType.None, openInBrowser: _ => false).RunAsync(arguments);

        return (exitCode, console.Output);
    }
}

internal interface IHookRecorder : IBaunBuild
{
    List<string> Calls { get; }
}

[Entry(nameof(Last))]
internal sealed partial class HookBuild :
    IHookRecorder,
    IOnBuildCreatedAsync,
    IOnBuildInitializedAsync,
    IOnStepStartedAsync,
    IOnStepSucceededAsync,
    IOnStepFailedAsync,
    IOnStepCompletedAsync,
    IOnBuildSucceededAsync,
    IOnBuildFailedAsync,
    IOnBuildCompletedAsync
{
    public List<string> Calls { get; } = [];

    /// <summary>
    /// The step that throws, if any.
    /// </summary>
    public string? FailingStep { get; init; }

    /// <summary>
    /// The hook that throws, such as <c>StepStarted</c>, if any.
    /// </summary>
    public string? FailingHook { get; init; }

    public Step First => _ => _
        .Executes(() => Execute(nameof(First)));

    public Step Last => _ => _
        .DependsOn(First)
        .Executes(async () =>
        {
            await Task.Yield();
            Execute(nameof(Last));
        });

    private void Execute(string step)
    {
        Calls.Add($"Execute {step}");

        if (step == FailingStep)
        {
            throw new InvalidOperationException("Boom");
        }
    }

    public Task OnBuildCreatedAsync() => Record("BuildCreated");

    public Task OnBuildInitializedAsync() => Record("BuildInitialized");

    public Task OnStepStartedAsync(string step) => Record("StepStarted", step);

    public Task OnStepSucceededAsync(string step) => Record("StepSucceeded", step);

    public Task OnStepFailedAsync(string step, Exception exception) => Record("StepFailed", $"{step} {exception.Message}");

    public Task OnStepCompletedAsync(string step) => Record("StepCompleted", step);

    public Task OnBuildSucceededAsync() => Record("BuildSucceeded");

    public async Task OnBuildFailedAsync()
    {
        await Task.Yield();
        await Record("BuildFailed");
    }

    public Task OnBuildCompletedAsync() => Record("BuildCompleted");

    private Task Record(string hook, string? detail = null)
    {
        Calls.Add(detail is null ? hook : $"{hook} {detail}");

        if (hook == FailingHook)
        {
            throw new InvalidOperationException($"Hook {hook}");
        }

        return Task.CompletedTask;
    }
}

[Entry(nameof(Failing))]
internal sealed partial class BuildFailedHookBuild : IOnBuildFailed
{
    public bool Failed { get; private set; }

    public Step Failing => _ => _
        .Executes(() => throw new InvalidOperationException("Boom"));

    public void OnBuildFailed() => Failed = true;
}

[Entry(nameof(Last))]
internal sealed partial class SyncHookBuild :
    IHookRecorder,
    IOnBuildCreated,
    IOnBuildInitialized,
    IOnStepStarted,
    IOnStepSucceeded,
    IOnStepFailed,
    IOnStepCompleted,
    IOnBuildSucceeded,
    IOnBuildFailed,
    IOnBuildCompleted
{
    public List<string> Calls { get; } = [];

    /// <summary>
    /// The step that throws, if any.
    /// </summary>
    public string? FailingStep { get; init; }

    /// <summary>
    /// The hook that throws, such as <c>StepStarted</c>, if any.
    /// </summary>
    public string? FailingHook { get; init; }

    public Step First => _ => _
        .Executes(() => Execute(nameof(First)));

    public Step Last => _ => _
        .DependsOn(First)
        .Executes(() => Execute(nameof(Last)));

    private void Execute(string step)
    {
        Calls.Add($"Execute {step}");

        if (step == FailingStep)
        {
            throw new InvalidOperationException("Boom");
        }
    }

    public void OnBuildCreated() => Record("BuildCreated");

    public void OnBuildInitialized() => Record("BuildInitialized");

    public void OnStepStarted(string step) => Record("StepStarted", step);

    public void OnStepSucceeded(string step) => Record("StepSucceeded", step);

    public void OnStepFailed(string step, Exception exception) => Record("StepFailed", $"{step} {exception.Message}");

    public void OnStepCompleted(string step) => Record("StepCompleted", step);

    public void OnBuildSucceeded() => Record("BuildSucceeded");

    public void OnBuildFailed() => Record("BuildFailed");

    public void OnBuildCompleted() => Record("BuildCompleted");

    private void Record(string hook, string? detail = null)
    {
        Calls.Add(detail is null ? hook : $"{hook} {detail}");

        if (hook == FailingHook)
        {
            throw new InvalidOperationException($"Hook {hook}");
        }
    }
}

#pragma warning disable BAUN024 // Tests that both forms run.
[Entry(nameof(Compile))]
internal sealed partial class BothFormsHookBuild : IOnStepSucceeded, IOnStepSucceededAsync
#pragma warning restore BAUN024
{
    public List<string> Calls { get; } = [];

    public Step Compile => _ => _
        .Executes(() => { });

    public void OnStepSucceeded(string step) => Calls.Add($"Sync {step}");

    public async Task OnStepSucceededAsync(string step)
    {
        await Task.Yield();
        Calls.Add($"Async {step}");
    }
}

[Module]
internal sealed partial class SyncHookModule : IOnStepSucceeded
{
    public List<string> Calls { get; } = [];

    public void OnStepSucceeded(string step) => Calls.Add($"Module {step}");
}

[Entry(nameof(Compile))]
[Uses<SyncHookModule>]
internal sealed partial class ModuleHookBuild : IOnStepSucceededAsync
{
    public List<string> Calls => SyncHookModule.Calls;

    public Step Compile => _ => _
        .Executes(() => { });

    public Task OnStepSucceededAsync(string step)
    {
        Calls.Add($"Build {step}");
        return Task.CompletedTask;
    }
}
