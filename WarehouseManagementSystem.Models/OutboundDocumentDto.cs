using System;
using System.ComponentModel.DataAnnotations;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Models
{
    public class OutboundDocumentDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Номер документа обязателен.")]
        [StringLength(50, ErrorMessage = "Номер документа не может превышать 50 символов.")]
        public string Number { get; set; }

        [Required(ErrorMessage = "CustomerId обязателен.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Дата документа обязательна.")]
        public DateTime Date { get; set; }

        public OutboundDocumentState State { get; set; } // Добавляем поле State
    }
}