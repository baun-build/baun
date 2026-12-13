partial class Build : IConfigureBuild
{
    public void Configure(BaunConfiguration config) => config
        .Logging(logging => logging
            .MinimumLevel(LogLevel.Information));
}
