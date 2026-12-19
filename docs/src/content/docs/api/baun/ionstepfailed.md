---
title: "IOnStepFailed"
description: "Runs code when a step fails."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnStepFailed
```

Runs code when a step fails. Implement it on the build class, or [`IOnStepFailedAsync`](../../baun/ionstepfailedasync/) for async code.

## Methods

### OnStepFailed

```csharp
void OnStepFailed(string step, Exception exception)
```

Runs after the step that fails.

Parameters:

- `step`: The name of the step.
- `exception`: The exception the step threw.
