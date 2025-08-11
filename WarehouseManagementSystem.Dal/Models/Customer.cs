using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WarehouseManagementSystem.Dal.Models
{
    // 3. Клиент (Customer)
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public int State { get; set; } // (0 - Active, 1 - Archived)

        // Связи
        public ICollection<OutboundDocument> OutboundDocuments { get; set; }
    }
}