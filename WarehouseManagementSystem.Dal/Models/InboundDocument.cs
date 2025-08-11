using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Dal.Models
{
    // 5. Документ поступления (InboundDocument)
    public class InboundDocument
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Номер документа обязателен.")]
        [StringLength(50, ErrorMessage = "Номер документа не может превышать 50 символов.")]
        public string Number { get; set; }

        [Required(ErrorMessage = "Дата документа обязательна.")]
        public DateTime Date { get; set; }

        public InboundDocumentState State { get; set; } // Добавляем поле State
    }
}