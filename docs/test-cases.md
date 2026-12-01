# API Test Cases

These cases describe the NUnit tests in `Foody/UnitTest1.cs`. They exercise the Story Spoiler HTTP API; they do not automate a browser or test the user interface.

## Preconditions

- The API is reachable at the base address configured in `UnitTest1.cs`.
- `SPOILER_USERNAME` and `SPOILER_PASSWORD` are set for a test account.
- The account is permitted to create, edit, list, and delete stories.

Tests 1–4 run in order and share the story created in test 1. Its title contains a unique run identifier. The fixture attempts to delete it during teardown if the normal delete test did not remove it.

## Cases

| # | Test | Request | Expected result |
|---|---|---|---|
| 1 | `CreateNewStory_ShouldReturnCreatedStory` | `POST /api/Story/Create` with title, description, and URL | `201 Created`; response contains a non-empty `storyId`. Returned story fields and message are checked when present. |
| 2 | `EditStory_ShouldReturnEditedStory` | `PUT /api/Story/Edit/{storyId}` for the story from test 1 | `200 OK`; success message is checked when present. |
| 3 | `GetAllStories_ShouldReturnNonEmptyList` | `GET /api/Story/All` | `200 OK`; response is a non-empty JSON array. |
| 4 | `DeleteStory_ShouldReturnSuccessMessage` | `DELETE /api/Story/Delete/{storyId}` for the story from test 1 | `200 OK`; if a JSON response with a message is returned, it is checked. |
| 5 | `CreateStory_WithoutRequiredFields_ShouldReturnBadRequest` | `POST /api/Story/Create` with only a URL | `400 Bad Request`; a non-empty error message is checked when present. |
| 6 | `EditNonExistingStory_ShouldReturnNotFound` | `PUT /api/Story/Edit/{randomId}` | `404 Not Found`; response contains `No spoilers`. |
| 7 | `DeleteNonExistingStory_ShouldReturnBadRequest` | `DELETE /api/Story/Delete/{randomId}` | `400 Bad Request`; response contains `Unable to delete this story spoiler!`. |

## Notes

- The first four tests are order-dependent because they share a created story.
- The list test checks only that the global list is non-empty; it does not assert that the created story appears in the list.
- Some response-field checks are conditional on the fields being present. Tightening those assertions is a future test-quality improvement.
- These requests modify data on the configured remote API. Use a disposable test account and a test environment when one is available.
