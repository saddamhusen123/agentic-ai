namespace E_Health_Products.Models
{
    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; }
        public decimal TotalAmount { get; set; }
        // You can also add properties for payment details, user information, etc.
    }
}
