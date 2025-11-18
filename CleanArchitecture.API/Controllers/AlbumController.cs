using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlbumController : ControllerBase
    {
        private readonly IAlbumService _albumService;

        public AlbumController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        [HttpGet("albums/{id:guid}")]
        public async Task<ActionResult<AlbumDto>> GetAlbumById(Guid id)
        {
            var album = await _albumService.GetAlbumById(id);
            return Ok(album);
        }

        [HttpGet("albums")]
        public async Task<ActionResult<List<AlbumDto>>> GetAlbums()
        {
            var albums = await _albumService.GetAlbums();
            return Ok(albums);
        }

        [HttpPost("albums")]
        public async Task<ActionResult<AlbumDto>> CreateAlbum(AlbumDto albumDto)
        {
            var createdAlbum = await _albumService.CreateAlbum(albumDto);
            return Ok(createdAlbum);
        }

        [HttpPut("albums/{id:guid}")]
        public async Task<ActionResult<AlbumDto>> UpdateAlbum(Guid id, AlbumDto albumDto)
        {
            var updatedAlbum = await _albumService.UpdateAlbum(id, albumDto);
            return Ok(updatedAlbum);
        }

        [HttpDelete("albums/{id:guid}")]
        public async Task<ActionResult> DeleteAlbum(Guid id)
        {
            var deletedAlbum = await _albumService.DeleteAlbum(id);
            return Ok(deletedAlbum);
        }
    }
}
