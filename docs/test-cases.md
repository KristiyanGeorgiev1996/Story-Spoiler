# API Test Cases

These cases describe the NUnit tests in `Foody/UnitTest1.cs`. They exercise the Story Spoiler HTTP API; they do not automate a browser or test the user interface.

## Preconditions

- The API is reachable at the base address configured in `UnitTest1.cs`.
- `SPOILER_USERNAME` and `SPOILER_PASSWORD` are set for a test account.
- The account is permitted to create, edit, list, and delete stories.

Tests 1–4 run in order and share the story created in test 1. Each run gives that story a unique title. Teardown attempts to remove the story if the normal delete test did not remove it.

## Cases

| # | Test | Request | Expected result |
|---|---|---|---|
| 1 | `CreateNewStory_ShouldReturnCreatedStory` | `POST /api/Story/Create` with title, description, and URL | `201 Created`. The response must contain a non-empty `storyId`, the expected title, description, URL, and the message `Successfully created!`. |
| 2 | `EditStory_ShouldReturnEditedStory` | `PUT /api/Story/Edit/{storyId}` for the story from test 1 | `200 OK`. The response must contain the message `Successfully updated!`. |
| 3 | `GetAllStories_ShouldReturnNonEmptyList` | `GET /api/Story/All` | `200 OK`; response is a non-empty JSON array. |
| 4 | `DeleteStory_ShouldReturnSuccessMessage` | `DELETE /api/Story/Delete/{storyId}` for the story from test 1 | `200 OK`. If the response body is non-empty, it must be valid JSON and contain the message `Deleted successfully!`. |
| 5 | `CreateStory_WithoutRequiredFields_ShouldReturnBadRequest` | `POST /api/Story/Create` with only a URL | `400 Bad Request`; response must contain a non-empty `message` property. |
| 6 | `EditNonExistingStory_ShouldReturnNotFound` | `PUT /api/Story/Edit/{randomId}` | `404 Not Found`; response contains `No spoilers`. |
| 7 | `DeleteNonExistingStory_ShouldReturnBadRequest` | `DELETE /api/Story/Delete/{randomId}` | `400 Bad Request`; response contains `Unable to delete this story spoiler!`. |

## Notes

- Tests 1–4 are order-dependent because they share the story created by test 1.
- The list test checks that the overall list is non-empty; it does not assert that the created story appears in it.
- Teardown attempts to delete the test story if it remains. The API's `200 OK`, `400 Bad Request`, and `404 Not Found` responses are accepted during cleanup.
- These requests modify data on the configured remote API. Use a disposable test account and a test environment when one is available.
