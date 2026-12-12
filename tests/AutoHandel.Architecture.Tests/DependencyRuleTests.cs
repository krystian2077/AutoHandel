using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace AutoHandel.Architecture.Tests;

/// <summary>
/// The dependency rule of Clean Architecture (ADR-001) as tests: dependencies point inwards only.
/// A forbidden "using" makes the build of the architecture tests red, not just a code review comment.
/// </summary>
public sealed class DependencyRuleTests
{
    [Fact]
    public void Domain_DependsOnNoOtherLayerAndNoEfCore() =>
        Types().That().ResideInNamespaceOrBelow(AppArchitecture.Domain)
            .Should().NotDependOnAny(Types().That()
                .ResideInNamespaceOrBelow(AppArchitecture.Application)
                .Or().ResideInNamespaceOrBelow(AppArchitecture.Infrastructure)
                .Or().ResideInNamespaceOrBelow(AppArchitecture.Presentation)
                .Or().ResideInNamespaceOrBelow(AppArchitecture.EntityFrameworkCore))
            .Because("the domain is plain C# with tax rules testable without a database or a window")
            .Check(AppArchitecture.Value);

    [Fact]
    public void Application_DependsNeitherOnInfrastructureNorPresentation() =>
        Types().That().ResideInNamespaceOrBelow(AppArchitecture.Application)
            .Should().NotDependOnAny(Types().That()
                .ResideInNamespaceOrBelow(AppArchitecture.Infrastructure)
                .Or().ResideInNamespaceOrBelow(AppArchitecture.Presentation)
                .Or().ResideInNamespaceOrBelow(AppArchitecture.EntityFrameworkCore))
            .Because("use cases talk to the outside world only through ports (interfaces) they own")
            .Check(AppArchitecture.Value);

    [Fact]
    public void Presentation_UsesInfrastructureOnlyInMauiProgram() =>
        Types().That().ResideInNamespaceOrBelow(AppArchitecture.Presentation)
            .And().DoNotHaveFullNameStartingWith(AppArchitecture.Presentation + ".MauiProgram")
            .Should().NotDependOnAny(Types().That().ResideInNamespaceOrBelow(AppArchitecture.Infrastructure))
            .Because("MauiProgram is the composition root; every other class gets services through interfaces")
            .Check(AppArchitecture.Value);
}
