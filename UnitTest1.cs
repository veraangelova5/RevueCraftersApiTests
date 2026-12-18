
using NUnit.Framework;
using RestSharp;
using RevueCraftersApiTests.Models;
using RevueCraftersApiTests.Services;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace RevueCraftersApiTests.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class UnitTests
    {
        private static RevueService revueService = null!;
        private static string lastRevueId = string.Empty;
        private static string revueTitle = string.Empty;

        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        [OneTimeSetUp]
        public async Task Setup()
        {
            string email = "vera123@test.com";
            string password = "vvvvvv";

            revueService = new RevueService();

            await revueService.Login(email, password);

            revueTitle = "Automation Test " + Guid.NewGuid();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            revueService?.Client?.Dispose();
        }

        // TEST 1 - CREATE REVUE

        [Test, Order(1)]
        public async Task CreateRevue_ShouldSucceed()
        {
            RevueDTO revue = new RevueDTO
            {
                Title = revueTitle,
                Url = "",
                Description = "Test description created with RestSharp."
            };

            RestRequest request =
                new RestRequest("/Revue/Create", Method.Post);

            request.AddJsonBody(revue);

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions)!;

            Assert.That(result.Msg,
                Is.EqualTo("Successfully created!"));
        }

        // TEST 2 - GET ALL REVUES

        [Test, Order(2)]
        public async Task GetAllRevues_ShouldReturnNonEmptyArray()
        {
            RestRequest request =
                new RestRequest("/Revue/All", Method.Get);

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            using JsonDocument document =
                JsonDocument.Parse(response.Content!);

            JsonElement revues = document.RootElement;

            Assert.That(revues.ValueKind,
                Is.EqualTo(JsonValueKind.Array));

            Assert.That(revues.GetArrayLength(),
                Is.GreaterThan(0));

            lastRevueId = string.Empty;

            foreach (JsonElement revue in revues.EnumerateArray())
            {
                string? title = GetProperty(revue, "title");

                if (title == revueTitle)
                {
                    lastRevueId =
                        GetProperty(revue, "id") ?? string.Empty;

                    break;
                }
            }

            Assert.That(lastRevueId,
                Is.Not.Null.And.Not.Empty);
        }

        // TEST 3 - EDIT REVUE

        [Test, Order(3)]
        public async Task EditLastRevue_ShouldSucceed()
        {
            Assert.That(lastRevueId,
                Is.Not.Null.And.Not.Empty);

            RevueDTO revue = new RevueDTO
            {
                Title = "Edited Automation Test",
                Url = "",
                Description = "Updated test description."
            };

            RestRequest request =
                new RestRequest("/Revue/Edit", Method.Put);

            request.AddQueryParameter("revueId", lastRevueId);
            request.AddJsonBody(revue);

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions)!;

            Assert.That(result.Msg,
                Is.EqualTo("Edited successfully"));
        }

        // TEST 4 - DELETE REVUE

        [Test, Order(4)]
        public async Task DeleteEditedRevue_ShouldSucceed()
        {
            Assert.That(lastRevueId,
                Is.Not.Null.And.Not.Empty);

            RestRequest request =
                new RestRequest("/Revue/Delete", Method.Delete);

            request.AddQueryParameter("revueId", lastRevueId);

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO result =
                JsonSerializer.Deserialize<ApiResponseDTO>(
                    response.Content!, JsonOptions)!;

            Assert.That(result.Msg,
                Is.EqualTo("The revue is deleted!"));
        }

        // TEST 5 - CREATE REVUE WITHOUT REQUIRED FIELDS

        [Test, Order(5)]
        public async Task CreateRevueWithoutRequiredFields_ShouldFail()
        {
            RestRequest request =
                new RestRequest("/Revue/Create", Method.Post);

            request.AddJsonBody(new
            {
                title = "",
                url = "",
                description = ""
            });

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.BadRequest));
        }

        // TEST 6 - EDIT NON-EXISTING REVUE

        [Test, Order(6)]
        public async Task EditNonExistingRevue_ShouldFail()
        {
            RevueDTO revue = new RevueDTO
            {
                Title = "Non-existing revue",
                Url = "",
                Description = "This revue does not exist."
            };

            RestRequest request =
                new RestRequest("/Revue/Edit", Method.Put);

            request.AddQueryParameter(
                "revueId",
                "00000000-0000-0000-0000-000000000000");

            request.AddJsonBody(revue);

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));
        }

        // TEST 7 - DELETE NON-EXISTING REVUE

        [Test, Order(7)]
        public async Task DeleteNonExistingRevue_ShouldFail()
        {
            RestRequest request =
                new RestRequest("/Revue/Delete", Method.Delete);

            request.AddQueryParameter(
                "revueId",
                "00000000-0000-0000-0000-000000000000");

            RestResponse response =
                await revueService.Client.ExecuteAsync(request);

            Assert.That(response.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound));
        }

        // HELPER METHOD

        private static string? GetProperty(
            JsonElement element,
            string propertyName)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (string.Equals(
                    property.Name,
                    propertyName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return property.Value.ToString();
                }
            }

            return null;
        }
    }
}
