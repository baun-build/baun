---
title: "IOnBuildFailed"
description: "Runs code when a build fails."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildFailed
```

Runs code when a build fails. Implement it on the build class, or [`IOnBuildFailedAsync`](../../baun/ionbuildfailedasync/) for async code.

## Methods

### OnBuildFailed

```csharp
void OnBuildFailed()
```

Runs after the last step when a step failed, or after [`IOnBuildInitialized`](../../baun/ionbuildinitialized/) throws, before the summary.
