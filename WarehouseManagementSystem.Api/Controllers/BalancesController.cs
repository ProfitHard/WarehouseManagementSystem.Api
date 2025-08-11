using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BalancesController : ControllerBase
    {
        private readonly IBalanceService _balanceService;

        public BalancesController(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BalanceDto>> GetBalance(int id)
        {
            var balance = await _balanceService.GetBalanceByIdAsync(id);
            if (balance == null)
            {
                return NotFound();
            }
            return Ok(balance);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BalanceDto>>> GetAllBalances()
        {
            var balances = await _balanceService.GetAllBalancesAsync();
            return Ok(balances);
        }

        [HttpPost]
        public async Task<ActionResult<BalanceDto>> CreateBalance(BalanceDto balanceDto)
        {
            try
            {
                var createdBalance = await _balanceService.CreateBalanceAsync(balanceDto);
                return CreatedAtAction(nameof(GetBalance), new { id = createdBalance.Id }, createdBalance);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message); // Если баланс уже существует
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the balance.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBalance(int id, BalanceDto balanceDto)
        {
            try
            {
                await _balanceService.UpdateBalanceAsync(id, balanceDto);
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
                return StatusCode(500, "An error occurred while updating the balance.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBalance(int id)
        {
            try
            {
                await _balanceService.DeleteBalanceAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Если количество не равно 0
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the balance.");
            }
        }

        // Новые эндпоинты для управления количеством
        [HttpPost("add-quantity")]
        public async Task<ActionResult<BalanceDto>> AddQuantity(int resourceId, int unitOfMeasureId, decimal quantity)
        {
            try
            {
                var updatedBalance = await _balanceService.AddQuantityToBalanceAsync(resourceId, unitOfMeasureId, quantity);
                return Ok(updatedBalance);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while adding quantity to balance.");
            }
        }

        [HttpPost("subtract-quantity")]
        public async Task<ActionResult<BalanceDto>> SubtractQuantity(int resourceId, int unitOfMeasureId, decimal quantity)
        {
            try
            {
                var updatedBalance = await _balanceService.SubtractQuantityFromBalanceAsync(resourceId, unitOfMeasureId, quantity);
                return Ok(updatedBalance);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Недостаточно запасов
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while subtracting quantity from balance.");
            }
        }
    }
}