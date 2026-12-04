using System.CommandLine;
using System.Diagnostics;

namespace DalamudDevCli;

internal static class NewCommandHandler
{
    private static readonly string[] KnownTemplates = { "NotNite", "DalaMock", "Zeffuro", "SamplePlugin" };

    public static async Task<int> Execute(string name, string template, string deployPath, string output)
    {
        template = string.IsNullOrWhiteSpace(template) ? "NotNite" : template;
        output = string.IsNullOrWhiteSpace(output) ? Directory.GetCurrentDirectory() : output;

        Console.WriteLine($"Scaffolding '{name}' from template '{template}'...");

        // Install template if needed
        var templatePackage = GetTemplatePackage(template);
        if (!await IsTemplateInstalled(templatePackage))
        {
            Console.WriteLine($"Installing template {templatePackage}...");
            var installResult = await RunDotnet($"new install {templatePackage}");
            if (installResult != 0) return installResult;
        }

        // Run dotnet new
        var templateName = GetTemplateShortName(template);
        var args = $"new {templateName} -n {name} -o \"{Path.Combine(output, name)}\"";
        var result = await RunDotnet(args);
        if (result != 0) return result;

        var projectDir = Path.Combine(output, name);
        Console.WriteLine($"\nCreated plugin at: {projectDir}");

        // Offer to configure deploy path
        if (!string.IsNullOrWhiteSpace(deployPath))
        {
            await ConfigureDeployPath(projectDir, name, deployPath);
        }

        Console.WriteLine("\nNext steps:");
        Console.WriteLine($"  cd {name}");
        Console.WriteLine("  dalamud-dev build --deploy    # Build and deploy to dev folder");
        Console.WriteLine("  dalamud-dev build --watch --deploy  # Watch mode with auto-deploy");

        return 0;
    }

    private static string GetTemplatePackage(string template) => template switch
    {
        "NotNite" => "NotNite.DalamudPluginTemplate",
        "DalaMock" => "DalaMock.PluginTemplate",
        "Zeffuro" => "Zeffuro.DalamudPluginTemplates",
        "SamplePlugin" => "Dalamud.SamplePlugin.Template",
        _ => $"Dalamud.{template}.Template"
    };

    private static string GetTemplateShortName(string template) => template switch
    {
        "NotNite" => "dalamud-plugin",
        "DalaMock" => "dalamud-plugin-dalamock",
        "Zeffuro" => "dalamud-plugin-zeffuro",
        "SamplePlugin" => "dalamud-sample-plugin",
        _ => $"dalamud-{template.ToLower()}-plugin"
    };

    private static async Task<bool> IsTemplateInstalled(string package)
    {
        var result = await RunDotnetCapture("new list");
        return result.Contains(package) || result.Contains(GetTemplateShortName(package.Split('.')[0]));
    }

    private static async Task<int> RunDotnet(string args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var proc = Process.Start(psi)!;
        var output = await proc.StandardOutput.ReadToEndAsync();
        var error = await proc.StandardError.ReadToEndAsync();
        await proc.WaitForExitAsync();

        if (!string.IsNullOrWhiteSpace(output)) Console.Write(output);
        if (!string.IsNullOrWhiteSpace(error)) Console.Error.Write(error);

        return proc.ExitCode;
    }

    private static async Task<string> RunDotnetCapture(string args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var proc = Process.Start(psi)!;
        var output = await proc.StandardOutput.ReadToEndAsync();
        await proc.WaitForExitAsync();
        return output;
    }

    private static async Task ConfigureDeployPath(string projectDir, string pluginName, string deployPath)
    {
        var csprojPath = Path.Combine(projectDir, $"{pluginName}.csproj");
        if (!File.Exists(csprojPath)) return;

        var content = await File.ReadAllTextAsync(csprojPath);
        var deployProp = $@"
  <PropertyGroup Condition=""'$(Configuration)' == 'Debug'"">
    <DalamudDevDeployPath>{deployPath}</DalamudDevDeployPath>
  </PropertyGroup>";

        if (!content.Contains("DalamudDevDeployPath"))
        {
            content = content.Replace("</Project>", $"{deployProp}\n</Project>");
            await File.WriteAllTextAsync(csprojPath, content);
            Console.WriteLine($"Configured deploy path in {pluginName}.csproj");
        }
    }
}