using RestSharp;
using RestSharp.Authenticators;
using System.Text.Json;

namespace RevueCraftersApiTests.Services
{
    public class RevueService
    {
        private const string BaseUrl =
            "http://144.91.123.158:91/api";

        public RestClient Client { get; private set; } = null!;

        public async Task Login(string email, string password)
        {
            RestClient authClient = new RestClient(BaseUrl);

            RestRequest request = new RestRequest(
                "/User/Authentication", Method.Post);

            request.AddJsonBody(new
            {
                email,
                password
            });

            RestResponse response =
                await authClient.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception(
                    $"Login failed: {response.StatusCode} - {response.Content}");
            }

            using JsonDocument document =
                JsonDocument.Parse(response.Content!);

            string? token = document.RootElement
                .GetProperty("accessToken")
                .GetString();

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new Exception("Access token is missing.");
            }

            Client = new RestClient(
                new RestClientOptions(BaseUrl)
                {
                    Authenticator = new JwtAuthenticator(token)
                });

            authClient.Dispose();
        }
    }
}
