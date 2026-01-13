using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistController : ControllerBase
    {
        private readonly IArtistService _artistService;

        public ArtistController(IArtistService artistService)
        {
            _artistService = artistService;
        }

        [HttpGet("artists/{id:guid}")]
        public async Task<ActionResult<ArtistDto>> GetArtistById(Guid id)
        {
            var artist = await _artistService.GetArtistByIdAsync(id);
            return Ok(artist);
        }

        [HttpGet("artists")]
        public async Task<ActionResult<List<ArtistDto>>> GetArtists()
        {
            var artists = await _artistService.GetArtistsAsync();
            return Ok(artists);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("artists")]
        public async Task<ActionResult<ArtistDto>> CreateArtist(ArtistDto artistDto)
        {
            var createdArtist = await _artistService.CreateArtistAsync(artistDto);
            return Ok(createdArtist);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("artists")]
        public async Task<ActionResult<ArtistDto>> UpdateArtist(ArtistDto artistDto)
        {
            var updatedArtist = await _artistService.UpdateArtistAsync(artistDto);
            return Ok(updatedArtist);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("artists/{id:guid}")]
        public async Task<ActionResult> DeleteArtist(Guid id)
        {
            var deletedArtist = await _artistService.DeleteArtistAsync(id);
            return Ok(deletedArtist);
        }
    }
}
