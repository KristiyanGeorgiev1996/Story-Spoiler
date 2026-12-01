# Testing Strategy

## Objective

This project verifies selected Story Spoiler API behavior through automated HTTP integration tests written in C# with NUnit and RestSharp. It does not contain UI automation, Selenium, or Page Object Model tests.

## Scope

The suite covers:

- Creating a story with valid data
- Editing and deleting a story created by the suite
- Retrieving the story list
- Rejecting a create request with missing required fields
- Editing and deleting a non-existent story ID

See [test-cases.md](test-cases.md) for the implemented scenarios and expected responses.

## Test design and execution

- The tests are in `Foody/UnitTest1.cs`.
- Tests 1–4 share a story created by test 1 and run in NUnit order; they are not independent.
- Each run uses a unique story title to reduce collisions with previous runs.
- Teardown attempts to remove the created story if the normal delete test did not remove it.
- Authentication uses the `SPOILER_USERNAME` and `SPOILER_PASSWORD` environment variables.
- The create test requires a non-empty story ID and checks the expected title, description, URL, and success message.
- The edit and invalid-create tests also require their expected response messages.

## Environment and data safety

The test client targets the API address configured in `Foody/UnitTest1.cs`. It sends real requests that can create, edit, list, and delete remote records. Use a disposable test account and, when available, a dedicated test or staging API. The repository does not include the API service or a local test server.

Cleanup can remove the created story when the API returns its ID and remains reachable during teardown. It cannot guarantee cleanup if the create request succeeds but does not return a usable ID, or if the API is unavailable during cleanup.

## Continuous integration

GitHub Actions restores, builds, and runs the test project on pushes and pull requests targeting `main`. The workflow reads credentials from repository Actions secrets. Secrets are not available to pull requests originating from forks.

The workflow reports output in the Actions job log. It does not publish a coverage report, screenshots, or a separate test report artifact.

## Current limitations and next improvements

1. Provide a dedicated test API environment or mock the service for repeatable, isolated tests.
2. Refactor the shared create/edit/list/delete flow so individual tests can run independently.
3. Assert that the created story appears in the list response.
4. Add explicit test reporting and coverage collection if the project needs those reports.
