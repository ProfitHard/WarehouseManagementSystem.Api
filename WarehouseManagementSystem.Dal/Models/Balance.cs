using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WarehouseManagementSystem.Dal.Models
{
    // 4. Баланс (Balance)
    public class Balance
    {
        [Key]
        public int Id { get; set; }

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