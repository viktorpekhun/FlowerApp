using FlowerGateway.API.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlowerGateway.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlowerController : ControllerBase
    {
        public readonly IFlowerService _flowerService;

        public FlowerController(IFlowerService flowerService)
        {
            _flowerService = flowerService;
        }

        [HttpPost("identify")]
        public async Task<IActionResult> Identify(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var result = await _flowerService.IdentifyFlowerAsync(file);

            if (result == null)
            {
                return StatusCode(502, "Error communicating with ML service or could not identify flower.");
            }
            return Ok(result);
        }
    }
}
