using System.CommandLine;
using System.Diagnostics;
using System.IO.Compression;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;

namespace DalamudDevCli;

internal static class BuildCommandHandler
{
    public static async Task<int> Execute(FileInfo? project, string configuration, bool watch, bool deploy, string deployPath)
    {
        project ??= FindProjectFile(Directory.GetCurrentDirectory());
        if (project == null)
        {
            Console.Error.WriteLine("No .csproj found. Specify --project or run from plugin directory.");
            return 1;
        }

        configuration = string.IsNullOrWhiteSpace(configuration) ? "Debug" : configuration;
        Console.WriteLine($"Building {project.Name} ({configuration})...");

        var buildArgs = $"build \"{project.FullName}\" -c {configuration} --no-restore";
        var result = await RunDotnet(buildArgs);
        if (result != 0) return result;

        Console.WriteLine("Build succeeded.");

        if (deploy)
        {
            var deployResult = await DeployCommandHandler.Execute(project, configuration, deployPath);
            if (deployResult != 0) return deployResult;
        }

        if (watch)
        {
            Console.WriteLine("Watching for changes... (Ctrl+C to stop)");
            return await WatchAndRebuild(project, configuration, deploy, deployPath);
        }

        return 0;
    }

    private static async Task<int> WatchAndRebuild(FileInfo project, string configuration, bool deploy, string deployPath)
    {
        var lastWrite = File.GetLastWriteTimeUtc(project.FullName);
        var csFiles = Directory.GetFiles(project.DirectoryName!, "*.cs", SearchOption.AllDirectories);

        try
        {
            while (true)
            {
                await Task.Delay(1000);

                var changed = csFiles.Any(f => File.GetLastWriteTimeUtc(f) > lastWrite)
                    || File.GetLastWriteTimeUtc(project.FullName) > lastWrite;

                if (changed)
                {
                    lastWrite = DateTime.UtcNow;
                    Console.WriteLine("\nChange detected, rebuilding...");
                    var result = await Execute(project, configuration, false, deploy, deployPath);
                    if (result != 0) Console.WriteLine("Build failed.");
                    else Console.WriteLine("Rebuild complete. Watching...");
                }
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nWatch stopped.");
            return 0;
        }
    }

    private static FileInfo? FindProjectFile(string dir)
    {
        var files = Directory.GetFiles(dir, "*.csproj", SearchOption.TopDirectoryOnly);
        return files.Length > 0 ? new FileInfo(files[0]) : null;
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
        var outputTask = proc.StandardOutput.ReadToEndAsync();
        var errorTask = proc.StandardError.ReadToEndAsync();

        await proc.WaitForExitAsync();

        var output = await outputTask;
        var error = await errorTask;

        if (!string.IsNullOrWhiteSpace(output)) Console.Write(output);
        if (!string.IsNullOrWhiteSpace(error)) Console.Error.Write(error);

        return proc.ExitCode;
    }
}