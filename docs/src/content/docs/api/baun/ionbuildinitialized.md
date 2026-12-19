---
title: "IOnBuildInitialized"
description: "Runs code when a build is initialized."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildInitialized
```

Runs code when a build is initialized. Implement it on the build class, or [`IOnBuildInitializedAsync`](../../baun/ionbuildinitializedasync/) for async code.

## Methods

### OnBuildInitialized

```csharp
void OnBuildInitialized()
```

Runs after baun sets the parameters and checks the requirements of the steps, right before the first step. It doesn't run for `--help`, `--plan` or a build that can't start, such as one with a missing parameter.

If it throws, the build fails without running any step.
