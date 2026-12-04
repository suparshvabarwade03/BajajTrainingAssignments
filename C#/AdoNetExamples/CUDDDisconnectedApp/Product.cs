namespace CUDDDisconnectedApp
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public double Price { get; set; }
        public int CategoryId { get; set; }
    }
}
