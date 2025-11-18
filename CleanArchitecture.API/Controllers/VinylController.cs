using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VinylController : ControllerBase
    {
        private readonly IVinylService _vinylService;

        public VinylController(IVinylService vinylService)
        {
            _vinylService = vinylService;
        }

        [HttpGet("vinyls/{id:guid}")]
        public async Task<ActionResult<VinylDto>> GetVinylById(Guid id)
        {
            var vinyl = await _vinylService.GetVinylById(id);
            return Ok(vinyl);
        }

        [HttpGet("vinyls")]
        public async Task<ActionResult<List<VinylDto>>> GetVinyls()
        {
            var vinyls = await _vinylService.GetVinyls();
            return Ok(vinyls);
        }

        [HttpPost("vinyls")]
        public async Task<ActionResult<VinylDto>> CreateVinyl(VinylDto vinylDto)
        {
            var createdVinyl = await _vinylService.CreateVinyl(vinylDto);
            return Ok(createdVinyl);
        }

        [HttpPut("vinyls/{id:guid}")]
        public async Task<ActionResult<VinylDto>> UpdateVinyl(Guid id, VinylDto vinylDto)
        {
            var updatedVinyl = await _vinylService.UpdateVinyl(id, vinylDto);
            return Ok(updatedVinyl);
        }

        [HttpDelete("vinyls/{id:guid}")]
        public async Task<ActionResult> DeleteVinyl(Guid id)
        {
            var deletedVinyl = await _vinylService.DeleteVinyl(id);
            return Ok(deletedVinyl);
        }
    }
}
