namespace E_Health_Products.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductURL { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
