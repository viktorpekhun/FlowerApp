using FlowerGateway.API.Data;
using FlowerGateway.API.Dtos;
using FlowerGateway.API.Models;
using FlowerGateway.API.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Text.Json;

namespace FlowerGateway.API.Services.Implementation
{
    public class FlowerService : IFlowerService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        public FlowerService(HttpClient httpClient, IConfiguration configuration, ApplicationDbContext dbContext)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _dbContext = dbContext;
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

        public async Task<List<FlowerInfoDto>> GetAllFlowersInfoAsync()
        {
            var flowers = await _dbContext.FlowerDescriptions
                .Select(flower => new FlowerInfoDto
                {
                    Id = flower.Id,
                    Name = flower.Name,
                    Description = flower.Description,
                    TimesIdentified = flower.TimesIdentified
                }).ToListAsync();
            return flowers;
        }

        public async Task<FlowerInfoDto> CreateFlowerAsync(CreateFlowerDto dto)
        {
            var flowerEntity = new FlowerDescription
            {
                Name = dto.Name,
                Description = dto.Description,
                TimesIdentified = 0
            };

            _dbContext.Add(flowerEntity);
            await _dbContext.SaveChangesAsync();

            return new FlowerInfoDto
            {
                Id = flowerEntity.Id,
                Name = flowerEntity.Name,
                Description = flowerEntity.Description,
                TimesIdentified = flowerEntity.TimesIdentified
            };
        }

        public async Task<FlowerInfoDto?> GetFirstOrDefaultAsync(Expression<Func<FlowerDescription, bool>> filter)
        {
            var entity = await _dbContext.FlowerDescriptions
                .AsNoTracking()
                .FirstOrDefaultAsync(filter);

            if (entity == null) return null;

            return new FlowerInfoDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                TimesIdentified = entity.TimesIdentified
            };
        }

        public async Task<bool> DeleteFlowerAsync(Guid id)
        {
            var entity = await _dbContext.FlowerDescriptions
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity == null) return false;

            _dbContext.FlowerDescriptions
                .Remove(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
