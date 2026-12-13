partial class Build
{
    Step Lint => _ => _
        .ProceedAfterFailure()
        .Executes(() =>
        {
            DotNet.Command(s => s.WithArguments("format", Solution, "--verify-no-changes"));
        });
}
