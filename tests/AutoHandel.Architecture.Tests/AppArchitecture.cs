using ArchUnitNET.Loader;
using AutoHandel.Application.Common.Messaging;
using AutoHandel.Domain.Common;
using AutoHandel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoHandel.Architecture.Tests;

/// <summary>
/// The four layers loaded once for all rules. ArchUnitNET reads the compiled code (Mono.Cecil),
/// so it can also read the MAUI Presentation dll without running it.
/// EF Core is loaded too: a rule can only see dependencies on types that are part of the loaded architecture,
/// so without it "Domain must not use EF Core" would pass even if it did.
/// </summary>
internal static class AppArchitecture
{
    public const string Domain = "AutoHandel.Domain";
    public const string Application = "AutoHandel.Application";
    public const string Infrastructure = "AutoHandel.Infrastructure";
    public const string Presentation = "AutoHandel.Presentation";
    public const string EntityFrameworkCore = "Microsoft.EntityFrameworkCore";

    public static ArchUnitNET.Domain.Architecture Value { get; } = new ArchLoader()
        .LoadAssemblies(
            typeof(Result).Assembly,
            typeof(IDispatcher).Assembly,
            typeof(AutoHandelDbContext).Assembly,
            typeof(DbContext).Assembly)
        .LoadFilteredDirectory(FindPresentationFolder(), "AutoHandel.Presentation.dll", SearchOption.TopDirectoryOnly)
        .Build();

    // The Presentation dll is built together with the solution (dotnet build / dotnet test on AutoHandel.sln),
    // in the same configuration (Debug/Release) as this test project.
    private static string FindPresentationFolder()
    {
        var testOutput = new DirectoryInfo(AppContext.BaseDirectory);
        var configuration = testOutput.Parent!.Name;
        var binFolder = Path.Combine(FindRepositoryRoot(testOutput), "src", Presentation, "bin", configuration);
        var dll = Directory.Exists(binFolder)
            ? Directory.EnumerateFiles(binFolder, Presentation + ".dll", SearchOption.AllDirectories).FirstOrDefault()
            : null;

        return dll is null
            ? throw new FileNotFoundException($"Build the whole solution first: {Presentation}.dll not found in {binFolder}.")
            : Path.GetDirectoryName(dll)!;
    }

    private static string FindRepositoryRoot(DirectoryInfo start)
    {
        var folder = start;
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AutoHandel.sln")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new DirectoryNotFoundException("AutoHandel.sln not found above the test output folder.");
    }
}
