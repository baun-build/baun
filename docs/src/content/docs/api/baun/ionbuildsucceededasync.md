---
title: "IOnBuildSucceededAsync"
description: "Runs async code when a build succeeds."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildSucceededAsync
```

Runs async code when a build succeeds. Implement it on the build class, or [`IOnBuildSucceeded`](../../baun/ionbuildsucceeded/) for sync code.

## Methods

### OnBuildSucceededAsync

```csharp
Task OnBuildSucceededAsync()
```

Runs after the last step when every step succeeded, before the summary.

If it throws, the build fails.
