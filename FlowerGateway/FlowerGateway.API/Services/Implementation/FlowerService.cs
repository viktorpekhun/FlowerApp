using FlowerGateway.API.Dtos;
using FlowerGateway.API.Services.Interface;
using System.Text.Json;

namespace FlowerGateway.API.Services.Implementation
{
    public class FlowerService : IFlowerService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public FlowerService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<FlowerResponse?> IdentifyFlowerAsync(IFormFile file)
        {
            var pythonUrl = _configuration["PythonServiceUrl"];
            if (string.IsNullOrEmpty(pythonUrl))
            {
                throw new Exception("PythonServiceUrl is not configured in appsettings.json");
            }

            using var content = new MultipartFormDataContent();
            using var fileStream = file.OpenReadStream();
            using var streamContent = new StreamContent(fileStream);
            content.Add(streamContent, "file", file.FileName);

            var response = await _httpClient.PostAsync(pythonUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var jsonString = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<FlowerResponse>(jsonString, options);
        }
    }
}
