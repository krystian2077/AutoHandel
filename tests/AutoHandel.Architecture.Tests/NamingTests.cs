using ArchUnitNET.xUnit;
using AutoHandel.Application.Common.Messaging;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace AutoHandel.Architecture.Tests;

/// <summary>Naming conventions from CLAUDE.md, so a class is easy to find by its role.</summary>
public sealed class NamingTests
{
    [Fact]
    public void UseCaseHandlers_EndWithHandler() =>
        Classes().That().ImplementInterface(typeof(ICommandHandler<,>))
            .Or().ImplementInterface(typeof(IQueryHandler<,>))
            // The pipeline decorators in Common also implement ICommandHandler but are not use cases.
            .And().DoNotResideInNamespaceOrBelow(AppArchitecture.Application + ".Common")
            .Should().HaveNameEndingWith("Handler")
            .WithoutRequiringPositiveResults()
            .Check(AppArchitecture.Value);

    [Fact]
    public void ViewModels_EndWithViewModel() =>
        Classes().That().AreAssignableTo(Classes().That()
                .HaveFullName(AppArchitecture.Presentation + ".ViewModels.Base.ViewModelBase"))
            // Abstract bases (ViewModelBase, later CollectionViewModel<T>) are not screens.
            .And().AreNotAbstract()
            .Should().HaveNameEndingWith("ViewModel")
            .Check(AppArchitecture.Value);
}
