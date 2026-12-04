# DalamudDevCli

[![GitHub license](https://img.shields.io/github/license/redivonaut/dalamud-dev-cli)](https://github.com/redivonaut/dalamud-dev-cli/blob/master/LICENSE)
[![CI status](https://img.shields.io/github/actions/workflow/status/redivonaut/dalamud-dev-cli/ci.yml?branch=master)](https://github.com/redivonaut/dalamud-dev-cli/actions/workflows/ci.yml)
[![NuGet Version](https://img.shields.io/nuget/v/DalamudDevCli.svg)](https://www.nuget.org/packages/DalamudDevCli)
[![NuGet Downloads](https://img.shields.io/nuget/dt/DalamudDevCli.svg)](https://www.nuget.org/packages/DalamudDevCli)

`dalamud-dev` is a command-line utility designed to streamline the local development loop for Final Fantasy XIV Dalamud plugins. 

It unifies scaffolding, building, watch-mode hot reloading, deployment to XIVLauncher's dev folder, and manifest/project validation into a single developer-friendly tool.

---

## Installation

```bash
# Install as a global .NET tool
dotnet tool install --global DalamudDevCli

# Or run directly from source
dotnet run --project src/DalamudDevCli -- --help
```

---

## Commands

| Command | Description | Example |
|---------|-------------|---------|
| `new <name>` | Scaffold a new plugin from templates | `dalamud-dev new MyPlugin --template NotNite` |
| `build` | Build the plugin project | `dalamud-dev build --project MyPlugin.csproj` |
| `build --watch --deploy` | Watch mode with auto-rebuild and deploy | `dalamud-dev build --watch --deploy` |
| `deploy` | Deploy built binaries to the dev plugin folder | `dalamud-dev deploy --deploy-path "C:\...\plugin\dev\MyPlugin"` |
| `validate` | Validate project setup and manifest | `dalamud-dev validate` |

---

## Quick Start

```bash
# 1. Create a new plugin with a target deploy path configured
dalamud-dev new MyPlugin --template NotNite --deploy-path "C:\Users\<YourUser>\AppData\Roaming\XIVLauncher\plugin\dev\MyPlugin"

# 2. Navigate into your plugin directory
cd MyPlugin

# 3. Build and deploy in one command
dalamud-dev build --deploy

# 4. Start development watch mode (auto-rebuilds and deploys on file changes)
dalamud-dev build --watch --deploy
```

---

## Supported Templates

- **`NotNite`** — `NotNite.DalamudPluginTemplate` (Default)
- **`DalaMock`** — `DalaMock.PluginTemplate` (Includes out-of-game test host)
- **`Zeffuro`** — `Zeffuro.DalamudPluginTemplates`
- **`SamplePlugin`** — Official Dalamud sample template

---

## Configuration

In your plugin's `.csproj`, you can specify a default deploy path so you don't have to pass `--deploy-path` every time:

```xml
<PropertyGroup Condition="'$(Configuration)' == 'Debug'">
  <DalamudDevDeployPath>C:\Users\<YourUser>\AppData\Roaming\XIVLauncher\plugin\dev\MyPlugin</DalamudDevDeployPath>
</PropertyGroup>
```

---

## Contributing

Contributions are welcome! Please check out [CONTRIBUTING.md](CONTRIBUTING.md) and our pinned [Roadmap Issue](https://github.com/redivonaut/dalamud-dev-cli/issues/9) to see how you can get involved.

## License

Distributed under the MIT License. See [LICENSE](LICENSE) for more information.
