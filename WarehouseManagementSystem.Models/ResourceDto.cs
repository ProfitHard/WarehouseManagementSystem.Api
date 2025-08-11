using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class ResourceDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование ресурса обязательно.")]
        [StringLength(255, ErrorMessage = "Наименование не может превышать 255 символов.")]
        public string Name { get; set; }

        [StringLength(1000, ErrorMessage = "Описание не может превышать 1000 символов.")]
        public string? Description { get; set; }

        // State может быть DTO, если у него есть специальные представления или правила
        public int State { get; set; }
    }
}