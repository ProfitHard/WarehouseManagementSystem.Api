using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class OutboundResourceDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "OutboundDocumentId обязателен.")]
        public int OutboundDocumentId { get; set; }

        [Required(ErrorMessage = "ResourceId обязателен.")]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "UnitOfMeasureId обязателен.")]
        public int UnitOfMeasureId { get; set; }

        [Required(ErrorMessage = "Количество обязательно.")]
        [Range(0, double.MaxValue, ErrorMessage = "Количество должно быть больше или равно 0.")]
        public decimal Quantity { get; set; }
    }
}