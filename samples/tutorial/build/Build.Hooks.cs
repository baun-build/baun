partial class Build : IOnBuildFailed
{
    public Task OnBuildFailedAsync()
    {
        Log.Information("Run the build again with --verbosity debug to see the output of every tool");
        return Task.CompletedTask;
    }
}
