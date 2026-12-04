# DalamudDevCli

CLI tool for Dalamud plugin development workflow.

```bash
# Install as global tool
dotnet tool install --global --add-source ./nupkg DalamudDevCli

# Or run directly
dotnet run --project src/DalamudDevCli -- --help
```

## Commands

| Command | Description |
|---------|-------------|
| `dalamud-dev new <name>` | Scaffold new plugin from template |
| `dalamud-dev build` | Build plugin project |
| `dalamud-dev build --watch --deploy` | Watch mode with auto-deploy to dev folder |
| `dalamud-dev deploy` | Deploy built plugin to dev folder |
| `dalamud-dev validate` | Validate manifest and project |

## Quick Start

```bash
# Create new plugin
dalamud-dev new MyPlugin --template NotNite --deploy-path "C:\Users\<YourUser>\AppData\Roaming\XIVLauncher\plugin\dev\MyPlugin"

# Build and deploy in one command
cd MyPlugin
dalamud-dev build --deploy

# Watch mode (rebuilds + deploys on file change)
dalamud-dev build --watch --deploy
```

## Templates Supported

- `NotNite` — `NotNite.DalamudPluginTemplate` (default)
- `DalaMock` — `DalaMock.PluginTemplate` (with test host)
- `Zeffuro` — `Zeffuro.DalamudPluginTemplates`
- `SamplePlugin` — Official Dalamud sample

## Deploy Path

Default deploy path: `C:\Users\<YourUser>\AppData\Roaming\XIVLauncher\plugin\dev\<YourPlugin>`

Override with `--deploy-path` or set in `.csproj`:
```xml
<PropertyGroup Condition="'$(Configuration)' == 'Debug'">
  <DalamudDevDeployPath>C:\Your\Path\Here</DalamudDevDeployPath>
</PropertyGroup>
```