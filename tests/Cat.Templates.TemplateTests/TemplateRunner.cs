using System.Diagnostics;
using System.Text;

namespace Cat.Templates.TemplateTests;

/// <summary>
/// Installs the template pack into its own template hive, so the templates of the developer are not touched,
/// and runs <c>dotnet</c> in a folder. The packed modules are the package source of every generated solution.
/// </summary>
public sealed class TemplateRunner
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    private readonly string _hive;
    private readonly string _packageFeed;

    public TemplateRunner(string root, string packageFeed)
    {
        _hive = Path.Combine(root, "hive");
        _packageFeed = packageFeed;
        Root = root;
    }

    public string Root { get; }

    /// <summary>The template hive of the runner, for a test that runs <c>dotnet new</c> itself.</summary>
    public string Hive => _hive;

    /// <summary>The pack, taken from the environment. It is null when the packs were not made, and the tests are skipped then.</summary>
    public static string? PackPath => Environment.GetEnvironmentVariable("CAT_TEMPLATE_PACK");

    /// <summary>The folder with the packed modules, taken from the environment.</summary>
    public static string? PackageFeed => Environment.GetEnvironmentVariable("CAT_PACKAGE_FEED");

    public async Task InstallAsync(string packPath)
    {
        Directory.CreateDirectory(Root);
        var result = await RunAsync("dotnet", $"new install \"{packPath}\" --debug:custom-hive \"{_hive}\"", Root);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);
    }

    /// <summary>Creates a solution with <c>cat-service</c> in a new folder and writes a NuGet.config that points to the packed modules.</summary>
    public async Task<string> CreateServiceAsync(string name, string options)
    {
        var folder = Path.Combine(Root, name);
        Directory.CreateDirectory(folder);
        var result = await RunAsync("dotnet", $"new cat-service -n {name} -o \"{folder}\" {options} --debug:custom-hive \"{_hive}\"", Root);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);

        await WriteNuGetConfigAsync(folder);
        return folder;
    }

    /// <summary>
    /// Creates a system with <c>cat-system</c> in a new folder. The template runs <c>cat-service</c> itself as a post action,
    /// so the call allows scripts and hands it the template hive of the runner.
    /// </summary>
    public async Task<string> CreateSystemAsync(string name, string firstService, string options)
    {
        var folder = Path.Combine(Root, name);
        Directory.CreateDirectory(folder);
        var result = await RunAsync(
            "dotnet",
            $"new cat-system -n {name} -o \"{folder}\" --FirstService {firstService} {options} --allow-scripts yes --TemplateHive \"{_hive}\" --debug:custom-hive \"{_hive}\"",
            Root);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);

        await WriteNuGetConfigAsync(folder);
        return folder;
    }

    /// <summary>Writes a NuGet.config that points to the packed modules, into the folder of a solution.</summary>
    public async Task WriteNuGetConfigAsync(string folder)
    {
        await File.WriteAllTextAsync(Path.Combine(folder, "NuGet.config"), $"""
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <packageSources>
                <clear />
                <add key="cat-local" value="{_packageFeed}" />
                <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
              </packageSources>
            </configuration>
            """);
    }

    /// <summary>Runs an item template, such as <c>cat-command</c>, in the folder of the solution of a service.</summary>
    public async Task RunItemAsync(string folder, string shortName, string itemName, string serviceName, string options = "")
    {
        var result = await RunAsync("dotnet", $"new {shortName} -n {itemName} --ServiceName {serviceName} {options} --debug:custom-hive \"{_hive}\"", folder);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);
    }

    /// <summary>Runs a project template, such as <c>cat-gateway</c>. It writes a project folder in the folder of the solution.</summary>
    public async Task RunProjectTemplateAsync(string folder, string shortName, string name)
    {
        var result = await RunAsync("dotnet", $"new {shortName} -n {name} --debug:custom-hive \"{_hive}\"", folder);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);
    }

    /// <summary>
    /// Adds a CAT package to a project of the service, with the version of the solution. An item template needs the package
    /// of its module, and the skill that runs the template adds it, so the test does the same.
    /// </summary>
    public async Task AddCatPackageAsync(string folder, string project, string package)
    {
        var props = await File.ReadAllTextAsync(Path.Combine(folder, "Directory.Packages.Cat.props"));
        var version = System.Text.RegularExpressions.Regex.Match(props, "<CatVersion>(.+?)</CatVersion>").Groups[1].Value;
        var projectFile = Path.Combine(folder, project, project + ".csproj");
        var result = await RunAsync("dotnet", $"add \"{projectFile}\" package {package} --version {version}", folder);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);
    }

    /// <summary>Adds a project to the <c>.slnx</c> solution of the service, as the project templates leave that to the developer.</summary>
    public async Task AddProjectToSolutionAsync(string folder, string solutionName, string projectFolder)
    {
        var solution = Path.Combine(folder, solutionName + ".slnx");
        var project = Path.Combine(folder, projectFolder, projectFolder + ".csproj");
        var result = await RunAsync("dotnet", $"sln \"{solution}\" add \"{project}\"", folder);
        Assert.That(result.ExitCode, Is.EqualTo(0), result.Output);
    }

    public Task<ProcessResult> DotnetAsync(string arguments, string workingDirectory) => RunAsync("dotnet", arguments, workingDirectory);

    /// <summary>Runs <c>dotnet</c> with one extra environment variable, such as the connection string a generated test reads.</summary>
    public Task<ProcessResult> DotnetAsync(string arguments, string workingDirectory, (string Name, string Value) variable) =>
        RunAsync("dotnet", arguments, workingDirectory, variable);

    private static async Task<ProcessResult> RunAsync(string fileName, string arguments, string workingDirectory, (string Name, string Value)? variable = null)
    {
        var startInfo = new ProcessStartInfo(fileName, arguments)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        // The generated solution must not pick up settings of the process that runs the test.
        startInfo.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        startInfo.Environment["DOTNET_NOLOGO"] = "1";
        startInfo.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        if (variable is { } extra) startInfo.Environment[extra.Name] = extra.Value;

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"Could not start {fileName}.");
        var output = new StringBuilder();
        process.OutputDataReceived += (_, e) => { if (e.Data is not null) { lock (output) { output.AppendLine(e.Data); } } };
        process.ErrorDataReceived += (_, e) => { if (e.Data is not null) { lock (output) { output.AppendLine(e.Data); } } };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        using var cts = new CancellationTokenSource(Timeout);
        try
        {
            await process.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            return new ProcessResult(-1, output + Environment.NewLine + $"Timed out after {Timeout}.");
        }

        return new ProcessResult(process.ExitCode, output.ToString());
    }
}

public sealed record ProcessResult(int ExitCode, string Output);
