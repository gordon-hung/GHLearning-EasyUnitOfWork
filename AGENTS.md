# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-unitofwork-sample**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-unitofwork-sample`
- Solution: `GHLearning.UnitOfWorkSample.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.UnitOfWorkSample.Repositories/GHLearning.UnitOfWorkSample.Repositories.csproj` (library/app)
  - `src/GHLearning.UnitOfWorkSample.Services/GHLearning.UnitOfWorkSample.Services.csproj` (library/app)
  - `src/GHLearning.UnitOfWorkSample.WebApi/GHLearning.UnitOfWorkSample.WebApi.csproj` (web)
  - `src/GHLearning.UnitOfWorkSample/GHLearning.UnitOfWorkSample.csproj` (library/app)
  - `tests/GHLearning.UnitOfWorkSample.RepositoryTests/GHLearning.UnitOfWorkSample.RepositoryTests.csproj` (tests)
  - `tests/GHLearning.UnitOfWorkSample.ServiceTests/GHLearning.UnitOfWorkSample.ServiceTests.csproj` (tests)
  - `tests/GHLearning.UnitOfWorkSample.WebApiTests/GHLearning.UnitOfWorkSample.WebApiTests.csproj` (tests)
  - `tests/GHLearning.UnitOfWorkSampleTests/GHLearning.UnitOfWorkSampleTests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- Tests must never contact a real service. `tests/Shared/SqliteTodoDatabase.cs` replaces MySQL with an in-memory SQLite database, so keep the SQL in repositories valid for both. Keep coverage at 80% or higher.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
