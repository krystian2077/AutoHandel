using System.Xml.Linq;
using AutoHandel.Domain.Common;
using AwesomeAssertions;

namespace AutoHandel.Presentation.Tests.Resources;

/// <summary>
/// Every value of a code list must have a Polish label in AppResources.resx (key "EnumName + MemberName"),
/// otherwise a list would show the English member name. Reads the .resx file, because the MAUI project
/// with the compiled resources cannot be referenced from here (ADR-025).
/// </summary>
public sealed class EnumResourcesTests
{
    public static TheoryData<Type> CodeLists() =>
    [
        typeof(CountryZone),
        typeof(PurchaseSourceType),
        typeof(ServiceProviderSpecialization),
        typeof(TaxScenarioKind),
    ];

    [Theory]
    [MemberData(nameof(CodeLists))]
    public void AppResources_EveryEnumValue_HasPolishLabel(Type codeList)
    {
        ArgumentNullException.ThrowIfNull(codeList);
        var keys = ResourceKeys();

        var missing = Enum.GetNames(codeList).Select(name => codeList.Name + name).Where(key => !keys.Contains(key));

        missing.Should().BeEmpty();
    }

    private static HashSet<string> ResourceKeys()
    {
        var resx = XDocument.Load(Path.Combine(FindRepositoryRoot(), "src", "AutoHandel.Presentation", "Resources", "Strings", "AppResources.resx"));
        return [.. resx.Root!.Elements("data").Select(d => (string)d.Attribute("name")!)];
    }

    private static string FindRepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AutoHandel.sln")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new DirectoryNotFoundException("AutoHandel.sln not found above the test output folder.");
    }
}
