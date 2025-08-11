using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WarehouseManagementSystem.Dal.Models
{
    // 2. Единица измерения (UnitOfMeasure)
    public class UnitOfMeasure
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } // Наименование (например, "шт.", "кг")

        public int State { get; set; } // (0 - Active, 1 - Archived)

        // Связи
        public ICollection<Balance> Balances { get; set; }
        public ICollection<InboundResource> InboundResources { get; set; }
        public ICollection<OutboundResource> OutboundResources { get; set; }
    }
}