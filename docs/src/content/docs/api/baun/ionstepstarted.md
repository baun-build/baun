---
title: "IOnStepStarted"
description: "Runs code when a step starts."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepStarted
```

Runs code when a step starts. Implement it on the build class, or [`IOnStepStartedAsync`](../../baun/ionstepstartedasync/) for async code.

## Methods

### OnStepStarted

```csharp
void OnStepStarted(string step)
```

Runs before the work of each step.

If it throws, the step fails without doing its work.

Parameters:

- `step`: The name of the step.
