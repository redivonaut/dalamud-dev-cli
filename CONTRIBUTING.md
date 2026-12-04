# Contributing to DalamudDevCli

First off, thank you for taking the time to contribute! 🎉

## Development Workflow

1. Fork and clone the repository.
2. Install .NET SDK (net8.0 or later).
3. Build and test locally:
   ```bash
   dotnet build src/DalamudDevCli/DalamudDevCli.csproj
   dotnet run --project src/DalamudDevCli -- --help
   ```
4. Run tests (if applicable).

## Submitting Pull Requests

1. Create a descriptive branch (`git checkout -b feat/my-new-command`).
2. Make your changes with clear, atomic commits.
3. Ensure the project builds successfully with zero errors.
4. Open a Pull Request against `master` describing your changes and use cases.

## Code Style

- Follow standard C# naming conventions and coding patterns.
- Keep commands concise and use `System.CommandLine` for CLI parsing.
- Always handle MSBuild project loading errors gracefully.
