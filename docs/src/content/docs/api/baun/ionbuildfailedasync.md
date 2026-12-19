---
title: "IOnBuildFailedAsync"
description: "Runs async code when a build fails."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildFailedAsync
```

Runs async code when a build fails. Implement it on the build class, or [`IOnBuildFailed`](../../baun/ionbuildfailed/) for sync code.

## Methods

### OnBuildFailedAsync

```csharp
Task OnBuildFailedAsync()
```

Runs after the last step when a step failed, or after [`IOnBuildInitialized`](../../baun/ionbuildinitialized/) throws, before the summary.
