using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnitOfMeasuresController : ControllerBase
    {
        private readonly IUnitOfMeasureService _unitOfMeasureService;

        public UnitOfMeasuresController(IUnitOfMeasureService unitOfMeasureService)
        {
            _unitOfMeasureService = unitOfMeasureService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UnitOfMeasureDto>> GetUnitOfMeasure(int id)
        {
            var unitOfMeasure = await _unitOfMeasureService.GetUnitOfMeasureByIdAsync(id);
            if (unitOfMeasure == null)
            {
                return NotFound();
            }
            return Ok(unitOfMeasure);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitOfMeasureDto>>> GetUnitOfMeasures()
        {
            var unitOfMeasures = await _unitOfMeasureService.GetAllUnitOfMeasuresAsync();
            return Ok(unitOfMeasures);
        }

        [HttpPost]
        public async Task<ActionResult<UnitOfMeasureDto>> CreateUnitOfMeasure(UnitOfMeasureDto unitOfMeasureDto)
        {
            try
            {
                var createdUnitOfMeasure = await _unitOfMeasureService.CreateUnitOfMeasureAsync(unitOfMeasureDto);
                return CreatedAtAction(nameof(GetUnitOfMeasure), new { id = createdUnitOfMeasure.Id }, createdUnitOfMeasure);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the unit of measure.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUnitOfMeasure(int id, UnitOfMeasureDto unitOfMeasureDto)
        {
            try
            {
                await _unitOfMeasureService.UpdateUnitOfMeasureAsync(id, unitOfMeasureDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating the unit of measure.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUnitOfMeasure(int id)
        {
            try
            {
                await _unitOfMeasureService.DeleteUnitOfMeasureAsync(id);
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the unit of measure.");
            }
        }
    }
}