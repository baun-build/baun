namespace Baun;

/// <summary>
/// Runs code when a build is created. Implement it on the build class, or <see cref="IOnBuildCreatedAsync"/> for async
/// code.
/// </summary>
public interface IOnBuildCreated
{
    /// <summary>
    /// Runs at the start of a run, before baun reads the arguments and sets the parameters.
    /// </summary>
    /// <remarks>If it throws, the build fails without running any step.</remarks>
    void OnBuildCreated();
}

/// <summary>
/// Runs async code when a build is created. Implement it on the build class, or <see cref="IOnBuildCreated"/> for sync
/// code.
/// </summary>
public interface IOnBuildCreatedAsync
{
    /// <inheritdoc cref="IOnBuildCreated.OnBuildCreated"/>
    Task OnBuildCreatedAsync();
}

/// <summary>
/// Runs code when a build is initialized. Implement it on the build class, or <see cref="IOnBuildInitializedAsync"/>
/// for async code.
/// </summary>
public interface IOnBuildInitialized
{
    /// <summary>
    /// Runs after baun sets the parameters and checks the requirements of the steps, right before the first step.
    /// It doesn't run for <c>--help</c>, <c>--plan</c> or a build that can't start, such as one with a missing parameter.
    /// </summary>
    /// <remarks>If it throws, the build fails without running any step.</remarks>
    void OnBuildInitialized();
}

/// <summary>
/// Runs async code when a build is initialized. Implement it on the build class, or <see cref="IOnBuildInitialized"/>
/// for sync code.
/// </summary>
public interface IOnBuildInitializedAsync
{
    /// <inheritdoc cref="IOnBuildInitialized.OnBuildInitialized"/>
    Task OnBuildInitializedAsync();
}

/// <summary>
/// Runs code when a step starts. Implement it on the build class, or <see cref="IOnStepStartedAsync"/> for async code.
/// </summary>
public interface IOnStepStarted
{
    /// <summary>
    /// Runs before the work of each step.
    /// </summary>
    /// <remarks>If it throws, the step fails without doing its work.</remarks>
    /// <param name="step">The name of the step.</param>
    void OnStepStarted(string step);
}

/// <summary>
/// Runs async code when a step starts. Implement it on the build class, or <see cref="IOnStepStarted"/> for sync code.
/// </summary>
public interface IOnStepStartedAsync
{
    /// <inheritdoc cref="IOnStepStarted.OnStepStarted"/>
    Task OnStepStartedAsync(string step);
}

/// <summary>
/// Runs code when a step succeeds. Implement it on the build class, or <see cref="IOnStepSucceededAsync"/> for async
/// code.
/// </summary>
public interface IOnStepSucceeded
{
    /// <summary>
    /// Runs after each step that succeeds.
    /// </summary>
    /// <remarks>If it throws, the step fails.</remarks>
    /// <param name="step">The name of the step.</param>
    void OnStepSucceeded(string step);
}

/// <summary>
/// Runs async code when a step succeeds. Implement it on the build class, or <see cref="IOnStepSucceeded"/> for sync
/// code.
/// </summary>
public interface IOnStepSucceededAsync
{
    /// <inheritdoc cref="IOnStepSucceeded.OnStepSucceeded"/>
    Task OnStepSucceededAsync(string step);
}

/// <summary>
/// Runs code when a step fails. Implement it on the build class, or <see cref="IOnStepFailedAsync"/> for async code.
/// </summary>
public interface IOnStepFailed
{
    /// <summary>
    /// Runs after the step that fails.
    /// </summary>
    /// <param name="step">The name of the step.</param>
    /// <param name="exception">The exception the step threw.</param>
    void OnStepFailed(string step, Exception exception);
}

/// <summary>
/// Runs async code when a step fails. Implement it on the build class, or <see cref="IOnStepFailed"/> for sync code.
/// </summary>
public interface IOnStepFailedAsync
{
    /// <inheritdoc cref="IOnStepFailed.OnStepFailed"/>
    Task OnStepFailedAsync(string step, Exception exception);
}

/// <summary>
/// Runs code when a step completes. Implement it on the build class, or <see cref="IOnStepCompletedAsync"/> for async
/// code.
/// </summary>
public interface IOnStepCompleted
{
    /// <summary>
    /// Runs after each step, whether it succeeds or fails.
    /// </summary>
    /// <param name="step">The name of the step.</param>
    void OnStepCompleted(string step);
}

/// <summary>
/// Runs async code when a step completes. Implement it on the build class, or <see cref="IOnStepCompleted"/> for sync
/// code.
/// </summary>
public interface IOnStepCompletedAsync
{
    /// <inheritdoc cref="IOnStepCompleted.OnStepCompleted"/>
    Task OnStepCompletedAsync(string step);
}

/// <summary>
/// Runs code when a build succeeds. Implement it on the build class, or <see cref="IOnBuildSucceededAsync"/> for async
/// code.
/// </summary>
public interface IOnBuildSucceeded
{
    /// <summary>
    /// Runs after the last step when every step succeeded, before the summary.
    /// </summary>
    /// <remarks>If it throws, the build fails.</remarks>
    void OnBuildSucceeded();
}

/// <summary>
/// Runs async code when a build succeeds. Implement it on the build class, or <see cref="IOnBuildSucceeded"/> for sync
/// code.
/// </summary>
public interface IOnBuildSucceededAsync
{
    /// <inheritdoc cref="IOnBuildSucceeded.OnBuildSucceeded"/>
    Task OnBuildSucceededAsync();
}

/// <summary>
/// Runs code when a build fails. Implement it on the build class, or <see cref="IOnBuildFailedAsync"/> for async code.
/// </summary>
public interface IOnBuildFailed
{
    /// <summary>
    /// Runs after the last step when a step failed, or after <see cref="IOnBuildInitialized"/> throws, before the summary.
    /// </summary>
    void OnBuildFailed();
}

/// <summary>
/// Runs async code when a build fails. Implement it on the build class, or <see cref="IOnBuildFailed"/> for sync code.
/// </summary>
public interface IOnBuildFailedAsync
{
    /// <inheritdoc cref="IOnBuildFailed.OnBuildFailed"/>
    Task OnBuildFailedAsync();
}

/// <summary>
/// Runs code when a build completes. Implement it on the build class, or <see cref="IOnBuildCompletedAsync"/> for async
/// code.
/// </summary>
public interface IOnBuildCompleted
{
    /// <summary>
    /// Runs after <see cref="IOnBuildSucceeded"/> or <see cref="IOnBuildFailed"/>, before the summary. Like them, it only
    /// runs when the build got as far as <see cref="IOnBuildInitialized"/>.
    /// </summary>
    void OnBuildCompleted();
}

/// <summary>
/// Runs async code when a build completes. Implement it on the build class, or <see cref="IOnBuildCompleted"/> for sync
/// code.
/// </summary>
public interface IOnBuildCompletedAsync
{
    /// <inheritdoc cref="IOnBuildCompleted.OnBuildCompleted"/>
    Task OnBuildCompletedAsync();
}
