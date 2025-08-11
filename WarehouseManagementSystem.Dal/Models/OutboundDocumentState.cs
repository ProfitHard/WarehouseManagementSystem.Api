namespace WarehouseManagementSystem.Dal.Models
{
    public enum OutboundDocumentState
    {
        New = 0,       // Новый
        InProcess = 1,  // В процессе (например, комплектация)
        Shipped = 2,   // Отгружен
        Canceled = 3    // Отменен
    }
}