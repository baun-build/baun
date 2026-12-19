using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Baun.SourceGenerators;

/// <summary>
/// Reports classes that implement both the sync and the async interface of a hook, such as <c>IOnStepSucceeded</c> and
/// <c>IOnStepSucceededAsync</c>, which runs the hook twice.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class HookInterfaceAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor HookIsImplementedTwice = new(
        id: "BAUN024",
        title: "Hook is implemented twice",
        messageFormat: "'{0}' implements both {1} and {1}Async, so both run; implement only one of them",
        category: "Baun",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    private static readonly ImmutableArray<string> Hooks = ImmutableArray.Create(
        "IOnBuildCreated",
        "IOnBuildInitialized",
        "IOnStepStarted",
        "IOnStepSucceeded",
        "IOnStepFailed",
        "IOnStepCompleted",
        "IOnBuildSucceeded",
        "IOnBuildFailed",
        "IOnBuildCompleted");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(HookIsImplementedTwice);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    private static void AnalyzeType(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;

        if (type.TypeKind is not (TypeKind.Class or TypeKind.Struct)
            || type.Locations.FirstOrDefault(location => location.IsInSource) is not { } location)
        {
            return;
        }

        foreach (string hook in Hooks)
        {
            // A type that gets both only from its base type is already reported on the base type.
            if (Implements(type.AllInterfaces, hook)
                && Implements(type.AllInterfaces, hook + "Async")
                && (Implements(type.Interfaces, hook) || Implements(type.Interfaces, hook + "Async")))
            {
                context.ReportDiagnostic(Diagnostic.Create(HookIsImplementedTwice, location, type.Name, hook));
            }
        }
    }

    private static bool Implements(ImmutableArray<INamedTypeSymbol> interfaces, string name) =>
        interfaces.Any(@interface => @interface.Name == name && BaunSymbols.IsInBaunNamespace(@interface));
}
