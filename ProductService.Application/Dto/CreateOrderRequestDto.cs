namespace ProductService.Application.Dto
{
    public class CreateOrderRequestDto
    {
        public Guid UserId { get; set; }
        public Guid VinylId { get; set; }
        public int Quantity { get; set; }
    }
}
