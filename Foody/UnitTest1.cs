using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Net;
using System.Text.Json;

namespace Spoiler
{
    [TestFixture]
    public class SpoilerTests
    {
        private RestClient _client = null!;
        private const string BaseUrl = "https://d3s5nxhwblsjbi.cloudfront.net";
        private string? _createdStoryId;
        private readonly string _testRunId = Guid.NewGuid().ToString("N");

        [OneTimeSetUp]
        public void Setup()
        {
            string username = GetRequiredEnvironmentVariable("SPOILER_USERNAME");
            string password = GetRequiredEnvironmentVariable("SPOILER_PASSWORD");
            string token = GetJwtToken(username, password);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            _client = new RestClient(options);
        }

        private static string GetRequiredEnvironmentVariable(string name)
        {
            string? value = Environment.GetEnvironmentVariable(name);

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Set the {name} environment variable before running the tests.");
            }

            return value;
        }

        private string GetJwtToken(string username, string password)
        {
            using var loginClient = new RestClient(BaseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { username, password });

            var response = loginClient.Execute(request);

            Assert.That(
                response.IsSuccessful,
                Is.True,
                $"Login failed: {response.StatusCode} - {response.Content}");

            JsonElement json = ParseJsonResponse(response.Content, "login");
            return GetRequiredStringProperty(json, "accessToken");
        }

        private static JsonElement ParseJsonResponse(string? content, string responseName)
        {
            Assert.That(
                content,
                Is.Not.Null.And.Not.Empty,
                $"The {responseName} response body should not be empty.");

            return JsonSerializer.Deserialize<JsonElement>(content!);
        }

        private static string GetRequiredStringProperty(
            JsonElement json,
            string propertyName)
        {
            Assert.That(
                json.ValueKind,
                Is.EqualTo(JsonValueKind.Object),
                "The response should be a JSON object.");

            Assert.That(
                json.TryGetProperty(propertyName, out JsonElement property),
                Is.True,
                $"Response should contain '{propertyName}'.");

            Assert.That(
                property.ValueKind,
                Is.EqualTo(JsonValueKind.String),
                $"Response property '{propertyName}' should be a string.");

            string? value = property.GetString();

            Assert.That(
                value,
                Is.Not.Null.And.Not.Empty,
                $"Response property '{propertyName}' should not be empty.");

            return value!;
        }

        [Test, Order(1)]
        public void CreateNewStory_ShouldReturnCreatedStory()
        {
            var newStory = new
            {
                title = $"My Test Story {_testRunId}",
                description = "This is a test description",
                url = "https://example.com/image.jpg"
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(newStory);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Created),
                "Status code should be 201 Created.");

            JsonElement jsonResponse = ParseJsonResponse(response.Content, "create story");

            // Store the ID first so teardown can still remove the story if a later
            // response assertion fails.
            _createdStoryId = GetRequiredStringProperty(jsonResponse, "storyId");

            Assert.That(
                GetRequiredStringProperty(jsonResponse, "title"),
                Is.EqualTo(newStory.title),
                "Title mismatch.");

            Assert.That(
                GetRequiredStringProperty(jsonResponse, "description"),
                Is.EqualTo(newStory.description),
                "Description mismatch.");

            Assert.That(
                GetRequiredStringProperty(jsonResponse, "url"),
                Is.EqualTo(newStory.url),
                "URL mismatch.");

            Assert.That(
                GetRequiredStringProperty(jsonResponse, "message"),
                Is.EqualTo("Successfully created!"),
                "Response message mismatch.");
        }

        [Test, Order(2)]
        public void EditStory_ShouldReturnEditedStory()
        {
            Assert.That(
                _createdStoryId,
                Is.Not.Null.And.Not.Empty,
                "The create test must provide a story ID before this test runs.");

            var updatedStory = new
            {
                title = $"Updated Test Story {_testRunId}",
                description = "This is an updated test description",
                url = "https://example.com/updated-image.jpg"
            };

            var request = new RestRequest(
                $"/api/Story/Edit/{_createdStoryId}",
                Method.Put);

            request.AddJsonBody(updatedStory);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Status code should be 200 OK.");

            JsonElement jsonResponse = ParseJsonResponse(response.Content, "edit story");

            Assert.That(
                GetRequiredStringProperty(jsonResponse, "message"),
                Is.EqualTo("Successfully updated!"),
                "Response message mismatch.");
        }

        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Status code should be 200 OK.");

            JsonElement jsonResponse = ParseJsonResponse(response.Content, "get all stories");

            Assert.That(
                jsonResponse.ValueKind,
                Is.EqualTo(JsonValueKind.Array),
                "Response should be a JSON array.");

            Assert.That(
                jsonResponse.GetArrayLength(),
                Is.GreaterThan(0),
                "Story list should not be empty.");
        }

        [Test, Order(4)]
        public void DeleteStory_ShouldReturnSuccessMessage()
        {
            Assert.That(
                _createdStoryId,
                Is.Not.Null.And.Not.Empty,
                "The create test must provide a story ID before this test runs.");

            var request = new RestRequest(
                $"/api/Story/Delete/{_createdStoryId}",
                Method.Delete);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                "Status code should be 200 OK.");

            if (!string.IsNullOrWhiteSpace(response.Content))
            {
                JsonElement jsonResponse = ParseJsonResponse(response.Content, "delete story");

                Assert.That(
                    GetRequiredStringProperty(jsonResponse, "message"),
                    Is.EqualTo("Deleted successfully!"),
                    "Response message mismatch.");
            }

            // The normal delete request succeeded, so teardown should not delete it again.
            _createdStoryId = null;
        }

        [Test, Order(5)]
        public void CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var incompleteStory = new
            {
                url = "https://example.com/image.jpg"
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(incompleteStory);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest),
                "Status code should be 400 Bad Request.");

            JsonElement jsonResponse = ParseJsonResponse(response.Content, "invalid create");

            string message = GetRequiredStringProperty(jsonResponse, "message");

            Assert.That(message, Is.Not.Empty, "Error message should not be empty.");
        }

        [Test, Order(6)]
        public void EditNonExistingStory_ShouldReturnNotFound()
        {
            string nonExistingStoryId = Guid.NewGuid().ToString();

            var updatedStory = new
            {
                title = "Non-existing Story",
                description = "Trying to edit a story that does not exist",
                url = "https://example.com/nonexistent.jpg"
            };

            var request = new RestRequest(
                $"/api/Story/Edit/{nonExistingStoryId}",
                Method.Put);

            request.AddJsonBody(updatedStory);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound),
                "Status code should be 404 Not Found.");

            Assert.That(
                response.Content,
                Does.Contain("No spoilers"),
                "Response should indicate that no matching story exists.");
        }

        [Test, Order(7)]
        public void DeleteNonExistingStory_ShouldReturnBadRequest()
        {
            string nonExistingStoryId = Guid.NewGuid().ToString();

            var request = new RestRequest(
                $"/api/Story/Delete/{nonExistingStoryId}",
                Method.Delete);

            var response = _client.Execute(request);

            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest),
                "Status code should be 400 Bad Request.");

            Assert.That(
                response.Content,
                Does.Contain("Unable to delete this story spoiler!"),
                "Response should indicate that the story could not be deleted.");
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            try
            {
                if (_client != null && !string.IsNullOrWhiteSpace(_createdStoryId))
                {
                    var request = new RestRequest(
                        $"/api/Story/Delete/{_createdStoryId}",
                        Method.Delete);

                    var response = _client.Execute(request);

                    // This API returns BadRequest when the story has already been removed.
                    Assert.That(
                        response.StatusCode,
                        Is.AnyOf(
                            HttpStatusCode.OK,
                            HttpStatusCode.BadRequest,
                            HttpStatusCode.NotFound),
                        $"Cleanup failed for test story {_createdStoryId}: " +
                        $"{response.StatusCode} - {response.Content}");

                    _createdStoryId = null;
                }
            }
            finally
            {
                _client?.Dispose();
            }
        }
    }
}
