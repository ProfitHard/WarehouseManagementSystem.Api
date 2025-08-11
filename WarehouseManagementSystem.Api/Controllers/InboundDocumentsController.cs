using Microsoft.AspNetCore.Mvc;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InboundDocumentsController : ControllerBase
    {
        private readonly IInboundDocumentService _inboundDocumentService;

        public InboundDocumentsController(IInboundDocumentService inboundDocumentService)
        {
            _inboundDocumentService = inboundDocumentService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InboundDocumentDto>> GetInboundDocument(int id)
        {
            var document = await _inboundDocumentService.GetInboundDocumentByIdAsync(id);
            if (document == null)
            {
                return NotFound();
            }
            return Ok(document);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InboundDocumentDto>>> GetInboundDocuments()
        {
            var documents = await _inboundDocumentService.GetAllInboundDocumentsAsync();
            return Ok(documents);
        }

        [HttpPost]
        public async Task<ActionResult<InboundDocumentDto>> CreateInboundDocument(InboundDocumentDto inboundDocumentDto)
        {
            try
            {
                var createdDocument = await _inboundDocumentService.CreateInboundDocumentAsync(inboundDocumentDto);
                return CreatedAtAction(nameof(GetInboundDocument), new { id = createdDocument.Id }, createdDocument);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the inbound document.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInboundDocument(int id, InboundDocumentDto inboundDocumentDto)
        {
            try
            {
                await _inboundDocumentService.UpdateInboundDocumentAsync(id, inboundDocumentDto);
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
                return StatusCode(500, "An error occurred while updating the inbound document.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInboundDocument(int id)
        {
            try
            {
                await _inboundDocumentService.DeleteInboundDocumentAsync(id);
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
                return StatusCode(500, "An error occurred while deleting the inbound document.");
            }
        }

        // --- Эндпоинты для работы с позициями документа ---
        [HttpPost("{documentId}/resources")]
        public async Task<ActionResult<InboundResourceDto>> AddInboundResource(int documentId, InboundResourceDto inboundResourceDto)
        {
            try
            {
                var createdResource = await _inboundDocumentService.AddInboundResourceAsync(documentId, inboundResourceDto);
                return CreatedAtAction(nameof(GetInboundDocument), new { id = documentId }, createdResource); // В идеале GetInboundResource, но пока так
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что нельзя добавить ресурс
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while adding resource to inbound document.");
            }
        }

        [HttpPut("{documentId}/resources/{inboundResourceId}")]
        public async Task<IActionResult> UpdateInboundResource(int documentId, int inboundResourceId, InboundResourceDto inboundResourceDto)
        {
            try
            {
                await _inboundDocumentService.UpdateInboundResourceAsync(documentId, inboundResourceId, inboundResourceDto);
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
                return StatusCode(500, "An error occurred while updating resource in inbound document.");
            }
        }

        [HttpDelete("{documentId}/resources/{inboundResourceId}")]
        public async Task<IActionResult> DeleteInboundResource(int documentId, int inboundResourceId)
        {
            try
            {
                await _inboundDocumentService.DeleteInboundResourceAsync(documentId, inboundResourceId);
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
                return StatusCode(500, "An error occurred while deleting resource from inbound document.");
            }
        }

        // --- Эндпоинт для проведения документа ---
        [HttpPost("{id}/process")]
        public async Task<IActionResult> ProcessInboundDocument(int id)
        {
            try
            {
                await _inboundDocumentService.ProcessInboundDocumentAsync(id);
                return Ok($"Inbound Document {id} processed successfully.");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // Сообщение о том, что документ уже проведен или есть другие ошибки
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing the inbound document.");
            }
        }
    }
}