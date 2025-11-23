using FlowerGateway.API.Dtos;

namespace FlowerGateway.API.Services.Interface
{
    public interface IFlowerService
    {
        Task<FlowerResponse?> IdentifyFlowerAsync(IFormFile file);
    }
}
