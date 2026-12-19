---
title: "IOnBuildCreatedAsync"
description: "Runs async code when a build is created."
editUrl: false
---

Namespace: `Baun`

```csharp
public interface IOnBuildCreatedAsync
```

Runs async code when a build is created. Implement it on the build class, or [`IOnBuildCreated`](../../baun/ionbuildcreated/) for sync code.

## Methods

### OnBuildCreatedAsync

```csharp
Task OnBuildCreatedAsync()
```

Runs at the start of a run, before baun reads the arguments and sets the parameters.

If it throws, the build fails without running any step.
