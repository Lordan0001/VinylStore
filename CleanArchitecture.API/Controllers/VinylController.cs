using Microsoft.AspNetCore.Authorization;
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
            var vinyl = await _vinylService.GetVinylByIdAsync(id);
            return Ok(vinyl);
        }

        [HttpGet("vinyls")]
        public async Task<ActionResult<List<VinylDto>>> GetVinyls()
        {
            var vinyls = await _vinylService.GetVinylsAsync();
            return Ok(vinyls);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("vinyls")]
        public async Task<ActionResult<VinylDto>> CreateVinyl(VinylDto vinylDto)
        {
            var createdVinyl = await _vinylService.CreateVinylAsync(vinylDto);
            return Ok(createdVinyl);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("vinyls")]
        public async Task<ActionResult<VinylDto>> UpdateVinyl(VinylDto vinylDto)
        {
            var updatedVinyl = await _vinylService.UpdateVinylAsync(vinylDto);
            return Ok(updatedVinyl);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("vinyls/{id:guid}")]
        public async Task<ActionResult> DeleteVinyl(Guid id)
        {
            var deletedVinyl = await _vinylService.DeleteVinylAsync(id);
            return Ok(deletedVinyl);
        }
    }
}
