using System.Diagnostics;
using System.IO.Compression;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;

namespace DalamudDevCli;

internal static class DeployCommandHandler
{
    private const string DefaultDeployPath = @"C:\Users\alyss\AppData\Roaming\XIVLauncher\plugin\dev\FFXIV.CwlsRelay";

    public static async Task<int> Execute(FileInfo? project, string configuration, string deployPath)
    {
        project ??= FindProjectFile(Directory.GetCurrentDirectory());
        if (project == null)
        {
            Console.Error.WriteLine("No .csproj found. Specify --project or run from plugin directory.");
            return 1;
        }

        configuration = string.IsNullOrWhiteSpace(configuration) ? "Debug" : configuration;
        deployPath = string.IsNullOrWhiteSpace(deployPath) ? DefaultDeployPath : deployPath;

        var deployDir = new DirectoryInfo(deployPath);
        if (!deployDir.Exists)
        {
            Console.WriteLine($"Creating deploy directory: {deployPath}");
            deployDir.Create();
        }

        // Get output path from project
        var outputPath = GetOutputPath(project, configuration);
        if (outputPath == null || !Directory.Exists(outputPath))
        {
            Console.Error.WriteLine($"Build output not found: {outputPath}");
            Console.Error.WriteLine("Run build first.");
            return 1;
        }

        Console.WriteLine($"Deploying from {outputPath} to {deployPath}...");

        // Copy DLL, JSON, deps.json, pdb
        var pluginName = Path.GetFileNameWithoutExtension(project.FullName);
        var filesToCopy = new[]
        {
            $"{pluginName}.dll",
            $"{pluginName}.json",
            $"{pluginName}.deps.json",
            $"{pluginName}.pdb",
        };

        int copied = 0;
        foreach (var file in filesToCopy)
        {
            var src = Path.Combine(outputPath, file);
            if (File.Exists(src))
            {
                var dst = Path.Combine(deployPath, file);
                File.Copy(src, dst, true);
                Console.WriteLine($"  Copied {file}");
                copied++;
            }
        }

        if (copied == 0)
        {
            Console.Error.WriteLine("No plugin files found to deploy.");
            return 1;
        }

        Console.WriteLine($"Deployed {copied} file(s) to {deployPath}");
        Console.WriteLine("Enable in-game with /xlplugins → FFXIV.CwlsRelay");
        return 0;
    }

    private static string? GetOutputPath(FileInfo project, string configuration)
    {
        try
        {
            var projectCollection = new ProjectCollection();
            var msbuildProject = projectCollection.LoadProject(project.FullName);
            var outputPathProp = msbuildProject.GetProperty("OutputPath");
            var baseOutputPath = outputPathProp?.EvaluatedValue ?? @"bin\{configuration}\net10.0-windows\";

            // Replace MSBuild properties
            var outputPath = baseOutputPath
                .Replace("$(Configuration)", configuration)
                .Replace("$(Platform)", "AnyCPU")
                .Replace("\\", Path.DirectorySeparatorChar.ToString());

            // Resolve relative to project directory
            if (!Path.IsPathRooted(outputPath))
            {
                outputPath = Path.GetFullPath(Path.Combine(project.DirectoryName!, outputPath));
            }

            return outputPath;
        }
        catch
        {
            // Fallback
            return Path.GetFullPath(Path.Combine(project.DirectoryName!, "bin", configuration, "net10.0-windows"));
        }
    }

    private static FileInfo? FindProjectFile(string dir)
    {
        var files = Directory.GetFiles(dir, "*.csproj", SearchOption.TopDirectoryOnly);
        return files.Length > 0 ? new FileInfo(files[0]) : null;
    }
}