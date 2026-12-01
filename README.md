# Story Spoiler API Tests

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![NUnit](https://img.shields.io/badge/Test%20framework-NUnit-orange)
![RestSharp](https://img.shields.io/badge/API%20client-RestSharp-2EA44F)
![CI](https://github.com/KristiyanGeorgiev1996/Story-Spoiler/actions/workflows/ci.yml/badge.svg)

## Overview

This repository contains a C# API test suite for the Story Spoiler service. It uses NUnit to organize tests and RestSharp to send HTTP requests. The suite checks story creation, editing, listing, deletion, and selected invalid-input cases.

These are API integration tests. The repository does not contain the Story Spoiler application itself, browser automation, Selenium tests, or a Page Object Model.

## Technology

- C# and .NET 8
- NUnit 3
- RestSharp
- GitHub Actions

## Repository structure

```text
Story-Spoiler/
├── .github/workflows/ci.yml
├── docs/
│   ├── ci-cd-pipeline.md
│   ├── test-cases.md
│   └── testing-strategy.md
├── Foody/
│   ├── Models/
│   │   ├── ApiResponseDTO.cs
│   │   └── StoryDTO.cs
│   ├── Spoiler.csproj
│   └── UnitTest1.cs
├── README.md
└── Spoiler.sln
```

## Test scenarios

The current suite contains seven ordered API tests:

1. Create a story and check the successful response and returned story ID.
2. Edit the story created by the first test.
3. Request all stories and check that the response is a non-empty JSON array.
4. Delete the created story.
5. Submit a create request without required fields and expect `400 Bad Request`.
6. Edit a random, non-existent story ID and expect `404 Not Found`.
7. Delete a random, non-existent story ID and expect `400 Bad Request`.

The create, edit, list, and delete tests share the story created in test 1, so the suite runs in the declared order. Each run gives its test story a unique title and attempts cleanup after the tests.

## Requirements

- .NET 8 SDK
- Access to the Story Spoiler API
- A test account with permission to create, edit, list, and delete stories

The API base address is currently configured in `Foody/UnitTest1.cs`. The tests make real HTTP requests and modify data on that API. Use a disposable test account and do not point the suite at data you need to preserve.

## Run locally

Open PowerShell in the repository root, the folder containing `Spoiler.sln`, and provide the test account credentials for that session:

```powershell
$env:SPOILER_USERNAME = Read-Host "Test account username"
$env:SPOILER_PASSWORD = Read-Host "Test account password"
dotnet test .\Foody\Spoiler.csproj
```

The test code reads credentials from `SPOILER_USERNAME` and `SPOILER_PASSWORD`. Do not put credentials in source files or commit them to Git.

## GitHub Actions

The workflow runs on pushes and pull requests targeting `main`. Add these repository secrets under **Settings → Secrets and variables → Actions**:

- `SPOILER_USERNAME`
- `SPOILER_PASSWORD`

The workflow passes them to the test process. GitHub does not provide repository secrets to workflows triggered by pull requests from forks, so those runs may fail at test setup unless the workflow is adjusted for that case.

## Documentation

- [Test cases](docs/test-cases.md)
- [Testing strategy](docs/testing-strategy.md)
- [CI/CD pipeline](docs/ci-cd-pipeline.md)

## Scope and limitations

This repository tests the service API; it does not test the user interface or implement the service. The test suite depends on the configured remote API and account. It does not currently use a local mock server, a dedicated staging URL, or publish a code coverage report.
