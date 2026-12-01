# CI Pipeline

## Workflow

The GitHub Actions workflow is `.github/workflows/ci.yml`. It runs on pushes and pull requests targeting `main` and performs these steps:

1. Checks out the repository.
2. Installs the .NET 8 SDK.
3. Restores NuGet packages.
4. Builds the solution.
5. Runs the NUnit tests.

## Required repository secrets

Add the following under **Settings → Secrets and variables → Actions → Repository secrets**:

| Secret name | Used for |
|---|---|
| `SPOILER_USERNAME` | Test account username used for API authentication |
| `SPOILER_PASSWORD` | Test account password used for API authentication |

The workflow maps these secrets to environment variables for the `dotnet test` step. Do not put credential values in the workflow or source code.

GitHub does not expose repository secrets to workflows triggered by pull requests from forks. Since the current workflow always runs the integration tests, such a run may fail during test setup when those variables are unavailable.

## Test target and data

The tests call the remote API configured in `Foody/UnitTest1.cs`. They are integration tests and can modify data on that service. Use a disposable test account and a dedicated test API when available.

## Reporting

The current workflow reports build and test output in the Actions job log. It does not upload a test report artifact or publish code coverage.
