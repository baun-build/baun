partial class Build
{
    [Parameter("Solution to build")]
    readonly Solution Solution;

    [Parameter("Configuration to build")]
    readonly Configuration Configuration = Configuration.Release;

    [Parameter("Names to greet")]
    readonly string[] Names = ["World"];

    [Parameter("API key for pushing packages to NuGet", Name = "nuget-api-key")]
    readonly string? NuGetApiKey;

    Step Greet => _ => _
        .DependsOn(Compile)
        .Executes(() =>
        {
            DotNet.Run(s => s
                .Project(Solution.GetProject("Greeter"))
                .Configuration(Configuration)
                .NoBuild()
                .WithLogger(new GreetingLogger())
                .ApplicationArguments(Names));
        });
}
