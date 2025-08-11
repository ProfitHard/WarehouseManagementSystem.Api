using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WarehouseManagementSystem.Dal.Models
{
    // 1. Ресурс (Resource)
    public class Resource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } // Наименование

        [MaxLength(1000)]
        public string? Description { get; set; } // Добавлено поле Description

        public int State { get; set; } // (0 - Active, 1 - Archived), используем int для простоты.

        // Связи
        public ICollection<Balance> Balances { get; set; }
        public ICollection<InboundResource> InboundResources { get; set; }
        public ICollection<OutboundResource> OutboundResources { get; set; }
    }
}
