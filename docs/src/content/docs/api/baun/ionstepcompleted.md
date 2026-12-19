---
title: "IOnStepCompleted"
description: "Runs code when a step completes."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepCompleted
```

Runs code when a step completes. Implement it on the build class, or [`IOnStepCompletedAsync`](../../baun/ionstepcompletedasync/) for async code.

## Methods

### OnStepCompleted

```csharp
void OnStepCompleted(string step)
```

Runs after each step, whether it succeeds or fails.

Parameters:

- `step`: The name of the step.
