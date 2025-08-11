using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseManagementSystem.Dal.Models
{
    // 6. Ресурс поступления (InboundResource)
    public class InboundResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InboundDocumentId { get; set; } // Foreign Key to InboundDocument
        [ForeignKey("InboundDocumentId")]
        public InboundDocument InboundDocument { get; set; }

        [Required]
        public int ResourceId { get; set; } // Foreign Key to Resource
        [ForeignKey("ResourceId")]
        public Resource Resource { get; set; }

        [Required]
        public int UnitOfMeasureId { get; set; } // Foreign Key to UnitOfMeasure
        [ForeignKey("UnitOfMeasureId")]
        public UnitOfMeasure UnitOfMeasure { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // тип данных для хранения количеств
        public decimal Quantity { get; set; }
    }
}