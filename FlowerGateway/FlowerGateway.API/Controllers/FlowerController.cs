using FlowerGateway.API.Dtos;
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
        public async Task<ActionResult> Identify(IFormFile file)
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

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var result = await _flowerService.GetAllFlowersInfoAsync();
            return Ok(result ?? new List<FlowerInfoDto>());
        }

        [HttpPost]
        public async Task<ActionResult<FlowerInfoDto>> Create([FromBody]CreateFlowerDto dto)
        {
            
            var flower = await _flowerService.CreateFlowerAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = flower.Id }, flower);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FlowerInfoDto>> GetById(Guid id)
        {
            var flower = await _flowerService.GetFirstOrDefaultAsync(e => e.Id == id);
            if (flower == null) return NotFound();
            return Ok(flower);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            bool success = await _flowerService.DeleteFlowerAsync(id);

            if (!success) return NotFound();
            return NoContent();
        }
        
    }
}
