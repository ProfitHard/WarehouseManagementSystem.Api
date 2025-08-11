using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OutboundDocumentsController : ControllerBase
    {
        private readonly IOutboundDocumentService _outboundDocumentService;

        public OutboundDocumentsController(IOutboundDocumentService outboundDocumentService)
        {
            _outboundDocumentService = outboundDocumentService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OutboundDocumentDto>> GetOutboundDocument(int id)
        {
            var document = await _outboundDocumentService.GetOutboundDocumentByIdAsync(id);
            if (document == null)
            {
                return NotFound();
            }
            return Ok(document);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OutboundDocumentDto>>> GetAllOutboundDocuments()
        {
            var documents = await _outboundDocumentService.GetAllOutboundDocumentsAsync();
            return Ok(documents);
        }

        [HttpPost]
        public async Task<ActionResult<OutboundDocumentDto>> CreateOutboundDocument(OutboundDocumentDto outboundDocumentDto)
        {
            try
            {
                var createdDocument = await _outboundDocumentService.CreateOutboundDocumentAsync(outboundDocumentDto);
                return CreatedAtAction(nameof(GetOutboundDocument), new { id = createdDocument.Id }, createdDocument);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the outbound document.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOutboundDocument(int id, OutboundDocumentDto outboundDocumentDto)
        {
            try
            {
                await _outboundDocumentService.UpdateOutboundDocumentAsync(id, outboundDocumentDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что документ нельзя изменить
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating the outbound document.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOutboundDocument(int id)
        {
            try
            {
                await _outboundDocumentService.DeleteOutboundDocumentAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что документ нельзя удалить
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the outbound document.");
            }
        }

        // --- Эндпоинты для работы с позициями документа ---
        [HttpPost("{documentId}/resources")]
        public async Task<ActionResult<OutboundResourceDto>> AddOutboundResource(int documentId, OutboundResourceDto outboundResourceDto)
        {
            try
            {
                var createdResource = await _outboundDocumentService.AddOutboundResourceAsync(documentId, outboundResourceDto);
                return CreatedAtAction(nameof(GetOutboundDocument), new { id = documentId }, createdResource); // В идеале GetOutboundResource, но пока так
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что нельзя добавить ресурс (недостаточно товара, документ не новый)
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while adding resource to outbound document.");
            }
        }

        [HttpPut("{documentId}/resources/{outboundResourceId}")]
        public async Task<IActionResult> UpdateOutboundResource(int documentId, int outboundResourceId, OutboundResourceDto outboundResourceDto)
        {
            try
            {
                await _outboundDocumentService.UpdateOutboundResourceAsync(documentId, outboundResourceId, outboundResourceDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что нельзя изменить ресурс
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating resource in outbound document.");
            }
        }

        [HttpDelete("{documentId}/resources/{outboundResourceId}")]
        public async Task<IActionResult> DeleteOutboundResource(int documentId, int outboundResourceId)
        {
            try
            {
                await _outboundDocumentService.DeleteOutboundResourceAsync(documentId, outboundResourceId);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что нельзя удалить ресурс
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting resource from outbound document.");
            }
        }

        // --- Эндпоинт для проведения документа (отгрузки) ---
        [HttpPost("{id}/process")]
        public async Task<IActionResult> ProcessOutboundDocument(int id)
        {
            try
            {
                await _outboundDocumentService.ProcessOutboundDocumentAsync(id);
                return Ok($"Outbound Document {id} processed successfully.");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что документ уже отгружен или есть другие ошибки
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing the outbound document.");
            }
        }
    }
}
