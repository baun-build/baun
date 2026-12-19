---
title: "IOnStepCompletedAsync"
description: "Runs async code when a step completes."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepCompletedAsync
```

Runs async code when a step completes. Implement it on the build class, or [`IOnStepCompleted`](../../baun/ionstepcompleted/) for sync code.

## Methods

### OnStepCompletedAsync

```csharp
Task OnStepCompletedAsync(string step)
```

Runs after each step, whether it succeeds or fails.

Parameters:

- `step`: The name of the step.
