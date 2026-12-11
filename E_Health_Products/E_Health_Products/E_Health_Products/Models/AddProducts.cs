namespace E_Health_Products.Models
{
    public class AddProducts
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Discreption { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
        public int ItemWeight { get; set; }
        public IFormFile ImageFileUpload { get; set; }

    }
}
