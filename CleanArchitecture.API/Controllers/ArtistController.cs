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
            var artist = await _artistService.GetArtistById(id);
            return Ok(artist);
        }

        [HttpGet("artists")]
        public async Task<ActionResult<List<ArtistDto>>> GetArtists()
        {
            var artists = await _artistService.GetArtists();
            return Ok(artists);
        }

        [HttpPost("artists")]
        public async Task<ActionResult<ArtistDto>> CreateArtist(ArtistDto artistDto)
        {
            var createdArtist = await _artistService.CreateArtist(artistDto);
            return Ok(createdArtist);
        }

        [HttpPut("artists/{id:guid}")]
        public async Task<ActionResult<ArtistDto>> UpdateArtist(Guid id, ArtistDto artistDto)
        {
            var updatedArtist = await _artistService.UpdateArtist(id, artistDto);
            return Ok(updatedArtist);
        }

        [HttpDelete("artists/{id:guid}")]
        public async Task<ActionResult> DeleteArtist(Guid id)
        {
            var deletedArtist = await _artistService.DeleteArtist(id);
            return Ok(deletedArtist);
        }
    }
}
