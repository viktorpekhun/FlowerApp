using FlowerGateway.API.Dtos;
using FlowerGateway.API.Models;
using System.Linq.Expressions;

namespace FlowerGateway.API.Services.Interface
{
    public interface IFlowerService
    {
        Task<FlowerResponse?> IdentifyFlowerAsync(IFormFile file);
        Task<List<FlowerInfoDto>> GetAllFlowersInfoAsync();
        Task<FlowerInfoDto> CreateFlowerAsync(CreateFlowerDto dto);
        Task<FlowerInfoDto?> GetFirstOrDefaultAsync(Expression<Func<FlowerDescription, bool>> filter);
        Task<bool> DeleteFlowerAsync(Guid id);

    }
}
