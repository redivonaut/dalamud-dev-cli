using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;

namespace DalamudDevCli;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        var rootCommand = new RootCommand("Dalamud plugin development CLI");

        rootCommand.AddCommand(new NewCommand());
        rootCommand.AddCommand(new BuildCommand());
        rootCommand.AddCommand(new ValidateCommand());
        rootCommand.AddCommand(new DeployCommand());

        return await rootCommand.InvokeAsync(args);
    }
}

file sealed class NewCommand : Command
{
    public NewCommand() : base("new", "Scaffold a new Dalamud plugin from a template")
    {
        var nameArg = new Argument<string>("name", "Plugin name (e.g., MyPlugin)");
        var templateOpt = new Option<string>("--template", "Template to use") { IsRequired = false };
        var deployPathOpt = new Option<string>("--deploy-path", "Dev plugin deploy path") { IsRequired = false };
        var outputDirOpt = new Option<string>("--output", "Output directory") { IsRequired = false };

        AddArgument(nameArg);
        AddOption(templateOpt);
        AddOption(deployPathOpt);
        AddOption(outputDirOpt);

        this.SetHandler(async (name, template, deployPath, output) =>
        {
            await NewCommandHandler.Execute(name, template, deployPath, output);
        }, nameArg, templateOpt, deployPathOpt, outputDirOpt);
    }
}

file sealed class BuildCommand : Command
{
    public BuildCommand() : base("build", "Build the plugin project")
    {
        var projectOpt = new Option<FileInfo?>("--project", "Path to .csproj") { IsRequired = false };
        var configOpt = new Option<string>("--configuration", "Build configuration") { IsRequired = false };
        var watchOpt = new Option<bool>("--watch", "Watch for changes and rebuild") { IsRequired = false };
        var deployOpt = new Option<bool>("--deploy", "Deploy to dev plugin folder after build") { IsRequired = false };
        var deployPathOpt = new Option<string>("--deploy-path", "Dev plugin deploy path") { IsRequired = false };

        AddOption(projectOpt);
        AddOption(configOpt);
        AddOption(watchOpt);
        AddOption(deployOpt);
        AddOption(deployPathOpt);

        this.SetHandler(async (project, config, watch, deploy, deployPath) =>
        {
            await BuildCommandHandler.Execute(project, config, watch, deploy, deployPath);
        }, projectOpt, configOpt, watchOpt, deployOpt, deployPathOpt);
    }
}

file sealed class ValidateCommand : Command
{
    public ValidateCommand() : base("validate", "Validate plugin manifest and project")
    {
        var projectOpt = new Option<FileInfo?>("--project", "Path to .csproj") { IsRequired = false };
        AddOption(projectOpt);

        this.SetHandler(async (project) =>
        {
            await ValidateCommandHandler.Execute(project);
        }, projectOpt);
    }
}

file sealed class DeployCommand : Command
{
    public DeployCommand() : base("deploy", "Deploy built plugin to dev plugin folder")
    {
        var projectOpt = new Option<FileInfo?>("--project", "Path to .csproj") { IsRequired = false };
        var configOpt = new Option<string>("--configuration", "Build configuration") { IsRequired = false };
        var deployPathOpt = new Option<string>("--deploy-path", "Dev plugin deploy path") { IsRequired = false };

        AddOption(projectOpt);
        AddOption(configOpt);
        AddOption(deployPathOpt);

        this.SetHandler(async (project, config, deployPath) =>
        {
            await DeployCommandHandler.Execute(project, config, deployPath);
        }, projectOpt, configOpt, deployPathOpt);
    }
}
