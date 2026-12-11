namespace E_Health_Products.Models
{
    public class SliderItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public double ItemWeight { get; set; } // Use double for ItemWeight if it's a floating-point number
        public string Discreption { get; set; }
        public decimal Price { get; set; } // Use decimal for Price if it's a monetary value
    }
}
