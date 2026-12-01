# Testing Strategy

## Objective

This project verifies selected Story Spoiler API behavior through automated HTTP integration tests written in C# with NUnit and RestSharp. It currently does not contain UI automation, Selenium, or Page Object Model tests.

## Scope

The suite covers:

- Creating a story with valid data
- Editing and deleting a story created by the suite
- Retrieving the story list
- Rejected create requests with missing required fields
- Requests to edit or delete a non-existent story ID

See [test-cases.md](test-cases.md) for the implemented scenarios and expected responses.

## Test design and execution

- The tests are in `Foody/UnitTest1.cs` and use NUnit ordering.
- Tests 1–4 share a story created by test 1; therefore, they are not independent and must run in order.
- Each run uses a unique story title to reduce collisions with previous runs.
- Teardown attempts to remove the story if the normal delete test did not remove it.
- Authentication uses `SPOILER_USERNAME` and `SPOILER_PASSWORD` environment variables.

## Environment and data safety

The test client currently targets the API address configured in `Foody/UnitTest1.cs`. It sends real requests that can create, edit, list, and delete remote records. Use a disposable account and, when available, a dedicated test or staging API. The repository does not include the API service or a local test server.

The cleanup reduces leftover test data but cannot guarantee cleanup if the create request succeeds and the API response does not return a usable story ID, or if the API is unavailable during teardown.

## Continuous integration

GitHub Actions restores, builds, and runs the test project on pushes and pull requests targeting `main`. The workflow reads the two credentials from repository Actions secrets. Secrets are not available to pull requests originating from forks.

The workflow currently prints test output in the Actions log. It does not publish a coverage report, screenshots, or a separate test report artifact.

## Current limitations and next improvements

1. Provide a dedicated test API environment or mock the service for repeatable isolated tests.
2. Refactor the shared create/edit/list/delete flow so individual tests can run independently.
3. Make required response fields mandatory in assertions instead of checking them only when present.
4. Assert that the created story appears in the list response.
5. Add explicit test reporting and coverage collection only when the project is ready to publish those measurements.
