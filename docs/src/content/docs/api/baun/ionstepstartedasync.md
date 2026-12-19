---
title: "IOnStepStartedAsync"
description: "Runs async code when a step starts."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepStartedAsync
```

Runs async code when a step starts. Implement it on the build class, or [`IOnStepStarted`](../../baun/ionstepstarted/) for sync code.

## Methods

### OnStepStartedAsync

```csharp
Task OnStepStartedAsync(string step)
```

Runs before the work of each step.

If it throws, the step fails without doing its work.

Parameters:

- `step`: The name of the step.
