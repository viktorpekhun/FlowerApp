using FlowerGateway.API.Data;
using FlowerGateway.API.Models;
using FlowerGateway.API.Services.Implementation;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using System.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowerGateway.Tests.Services
{
    public class FlowerServiceTests : IDisposable
    {
        private readonly FlowerService _sut;
        private readonly ApplicationDbContext _dbContext;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<HttpMessageHandler> _httpHandlerMock;
        private readonly HttpClient _httpClient;

        public FlowerServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new ApplicationDbContext(options);

            _configMock = new Mock<IConfiguration>();
            _configMock.Setup(c => c["PythonServiceUrl"]).Returns("http://fake-python-service.com/predict");

            _httpHandlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_httpHandlerMock.Object);

            _sut = new FlowerService(_httpClient, _configMock.Object, _dbContext);
        }

        [Fact]
        public async Task GetAllFlowersInfoAsync_ShouldReturnFlowersFromDatabase()
        {
            // arrange
            _dbContext.FlowerDescriptions.Add(new FlowerDescription { Id = Guid.NewGuid(), Name = "Flower1", Description = "Flower1 Description", TimesIdentified = 0 });
            _dbContext.FlowerDescriptions.Add(new FlowerDescription { Id = Guid.NewGuid(), Name = "Flower2", Description = "Flower2 Description", TimesIdentified = 6 });
            await _dbContext.SaveChangesAsync();
            // act
            var result = await _sut.GetAllFlowersInfoAsync();
            // assert
            result.Should().HaveCount(2);
            result.Should().Contain(f => f.Name == "Flower1");
        }

        [Fact]
        public async Task GetAllFlowersInfoAsync_ShouldReturnEmptyList_WhenNoFlowersExist()
        {
            // arrange 
            // no data

            // act
            var result = await _sut.GetAllFlowersInfoAsync();

            // assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAllFlowersInfoAsync_ShouldMapAllFieldsCorrectly()
        {
            // Arrange
            var originalEntity = new FlowerDescription
            {
                Id = Guid.NewGuid(),
                Name = "Orchid",
                Description = "Exotic flower",
                TimesIdentified = 42
            };
            _dbContext.FlowerDescriptions.Add(originalEntity);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _sut.GetAllFlowersInfoAsync();

            // Assert
            var flowerDto = result.First();
            flowerDto.Id.Should().Be(originalEntity.Id);
            flowerDto.Name.Should().Be(originalEntity.Name);
            flowerDto.Description.Should().Be(originalEntity.Description);
            flowerDto.TimesIdentified.Should().Be(originalEntity.TimesIdentified);
        }
        public void Dispose()
        {
            _dbContext.Database.EnsureDeleted();
            _dbContext.Dispose();
            _httpClient.Dispose();
        }
    }
}
