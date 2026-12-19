---
title: "IOnBuildSucceeded"
description: "Runs code when a build succeeds."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildSucceeded
```

Runs code when a build succeeds. Implement it on the build class, or [`IOnBuildSucceededAsync`](../../baun/ionbuildsucceededasync/) for async code.

## Methods

### OnBuildSucceeded

```csharp
void OnBuildSucceeded()
```

Runs after the last step when every step succeeded, before the summary.

If it throws, the build fails.
