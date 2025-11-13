namespace ProductService.Domain.Models
{
    public class Stock
    {
        public Guid Id { get; set; }

        public Guid VinylId { get; set; }
        public Vinyl Vinyl { get; set; } = null!;

        public int Quantity { get; set; }

        public bool IsAvailable => Quantity > 0;
        public void DecreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Out of stock");

            if (Quantity < amount)
                throw new InvalidOperationException(
                    $"Avaible: {Quantity}, Requested: {amount}.");

            Quantity -= amount;
        }
    }
}
