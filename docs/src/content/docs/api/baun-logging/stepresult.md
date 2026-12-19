---
title: "StepResult"
description: "The result of a step in a run, as listed by BuildSummaryContext and BaunBuild.StepResults."
editUrl: false
---

Namespace: `Baun.Logging`

```csharp
public sealed record StepResult
```

The result of a step in a run, as listed by [`BuildSummaryContext`](../../baun-logging/buildsummarycontext/) and [`BaunBuild.StepResults`](../../baun/baunbuild/#stepresults).

## Constructors

### StepResult(string, StepStatus, TimeSpan?, Exception?)

```csharp
public StepResult(string Name, StepStatus Status, TimeSpan? Duration, Exception? Exception = null)
```

The result of a step in a run, as listed by [`BuildSummaryContext`](../../baun-logging/buildsummarycontext/) and [`BaunBuild.StepResults`](../../baun/baunbuild/#stepresults).

Parameters:

- `Name`: The name of the step.
- `Status`: How the step ended.
- `Duration`: How long the step ran, or `null` when it didn't run.
- `Exception`: The exception that failed or canceled the step, otherwise `null`.

## Properties

### Duration

```csharp
public TimeSpan? Duration { get; init; }
```

How long the step ran, or `null` when it didn't run.

### Exception

```csharp
public Exception? Exception { get; init; }
```

The exception that failed or canceled the step, otherwise `null`.

### Name

```csharp
public string Name { get; init; }
```

The name of the step.

### Status

```csharp
public StepStatus Status { get; init; }
```

How the step ended.
