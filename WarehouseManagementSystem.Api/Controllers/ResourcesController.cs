using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourcesController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResourceDto>> GetResource(int id)
        {
            var resource = await _resourceService.GetResourceByIdAsync(id);
            if (resource == null)
            {
                return NotFound();
            }
            return Ok(resource);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceDto>>> GetResources()
        {
            var resources = await _resourceService.GetAllResourcesAsync();
            return Ok(resources);
        }

        [HttpPost]
        public async Task<ActionResult<ResourceDto>> CreateResource(ResourceDto resourceDto)
        {
            try
            {
                var createdResource = await _resourceService.CreateResourceAsync(resourceDto);
                return CreatedAtAction(nameof(GetResource), new { id = createdResource.Id }, createdResource);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); // Обработка ошибок валидации
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the resource."); // Общая обработка ошибок
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResource(int id, ResourceDto resourceDto)
        {
            try
            {
                await _resourceService.UpdateResourceAsync(id, resourceDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating the resource.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            try
            {
                await _resourceService.ArchiveResourceAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the resource.");
            }
        }
    }
}
