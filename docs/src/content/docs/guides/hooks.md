---
title: Hooks
description: Run code at points of a build, such as when a step fails.
---

To run code at points of a build, such as when a step fails, implement a hook interface on the build class. Each interface has one method, and a build implements only the ones it needs, in a sync or an async form:

```csharp
[Entry(nameof(Test))]
partial class Build : IOnStepFailed, IOnBuildFailedAsync
{
    public void OnStepFailed(string step, Exception exception) =>
        Log.Warning("{Step} failed: {Message}", step, exception.Message);

    public async Task OnBuildFailedAsync() => await NotifyTeamAsync("The build failed");

    // ...
}
```

## Available Hooks

| Interface | Method | Runs |
|---|---|---|
| `IOnBuildCreated` | `OnBuildCreated()` | At the start of a run, before baun reads the arguments and sets the parameters |
| `IOnBuildInitialized` | `OnBuildInitialized()` | After the parameters are set and the requirements are checked, right before the first step |
| `IOnStepStarted` | `OnStepStarted(step)` | Before the work of each step |
| `IOnStepSucceeded` | `OnStepSucceeded(step)` | After each step that succeeds |
| `IOnStepFailed` | `OnStepFailed(step, exception)` | After the step that fails, with its exception |
| `IOnStepCompleted` | `OnStepCompleted(step)` | After each step, whether it succeeds or fails |
| `IOnBuildSucceeded` | `OnBuildSucceeded()` | After the last step when every step succeeded |
| `IOnBuildFailed` | `OnBuildFailed()` | After the last step when a step failed |
| `IOnBuildCompleted` | `OnBuildCompleted()` | After `IOnBuildSucceeded` or `IOnBuildFailed` |

The async interface of each hook has the same name with `Async` at the end, such as `IOnStepFailedAsync` with `OnStepFailedAsync(step, exception)`. Implement only one of the two for each hook: a class that implements both runs both and gets the warning [BAUN024](../../reference/diagnostics/#baun024).

The step argument is the name of the step, such as Compile. To see how the other steps ended, such as in `IOnBuildFailed`, read [`StepResults`](../../guides/control-flow/#failures). The step hooks don't run for a skipped step, such as one whose [condition](../../guides/control-flow/#conditions) is false, or for a [group](../../guides/concept/#grouping-steps) that succeeds. When a step that [proceeds after a failure](../../guides/control-flow/#failures) fails, `IOnBuildFailed` runs after the remaining steps.

`IOnBuildInitialized` and the build hooks after it only run for a build that starts its steps, not for `--help`, `--plan` or an error such as a missing parameter. See [How a Run Works](../../guides/concept/#how-a-run-works) for the order of a run.

A [module](../../guides/modules/) can implement the hook interfaces too. Its hooks run after those of the build class.

## Hooks in the Configuration

The [configuration](../../customization/configuration/) of a build can add hooks too, which makes them easy to share between builds. Each `On...` method takes a method or an async method, and can be called more than once:

```csharp
public void Configure(BaunConfiguration config) => config
    .OnStepFailed((step, exception) => Log.Warning("{Step} failed: {Message}", step, exception.Message))
    .OnBuildFailed(() => NotifyTeamAsync("The build failed"));
```

They run in the order they are added, after the interface of the same name, and fail the same way.

## Exceptions in Hooks

An exception in `IOnStepStarted` or `IOnStepSucceeded` fails the step. An exception in any other hook is written as an error and fails the build. If `IOnBuildCreated` or `IOnBuildInitialized` throws, no step runs.
