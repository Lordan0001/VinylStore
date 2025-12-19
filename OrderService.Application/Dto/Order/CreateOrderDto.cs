namespace OrderService.Application.Dto.Order
{
    public class CreateOrderDto
    {
        public Guid UserId { get; set; }
        public Guid VinylId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
