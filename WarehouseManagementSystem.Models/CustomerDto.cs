using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class CustomerDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование клиента обязательно.")]
        [StringLength(255, ErrorMessage = "Наименование не может превышать 255 символов.")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Адрес не может превышать 500 символов.")]
        public string? Address { get; set; }

        public int State { get; set; }
    }
}