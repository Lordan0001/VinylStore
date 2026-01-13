using Microsoft.AspNetCore.Authorization;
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
            var album = await _albumService.GetAlbumByIdAsync(id);
            return Ok(album);
        }

        [HttpGet("albums")]
        public async Task<ActionResult<List<AlbumDto>>> GetAlbums()
        {
            var albums = await _albumService.GetAlbumsAsync();
            return Ok(albums);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("albums")]
        public async Task<ActionResult<AlbumDto>> CreateAlbum(AlbumDto albumDto)
        {
            var createdAlbum = await _albumService.CreateAlbumAsync(albumDto);
            return Ok(createdAlbum);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("albums")]
        public async Task<ActionResult<AlbumDto>> UpdateAlbum(AlbumDto albumDto)
        {
            var updatedAlbum = await _albumService.UpdateAlbumAsync(albumDto);
            return Ok(updatedAlbum);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("albums/{id:guid}")]
        public async Task<ActionResult> DeleteAlbum(Guid id)
        {
            var deletedAlbum = await _albumService.DeleteAlbumAsync(id);
            return Ok(deletedAlbum);
        }
    }
}
