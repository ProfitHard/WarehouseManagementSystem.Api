using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class UnitOfMeasureDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование единицы измерения обязательно.")]
        [StringLength(50, ErrorMessage = "Наименование не может превышать 50 символов.")]
        public string Name { get; set; }

        public int State { get; set; }
    }
}