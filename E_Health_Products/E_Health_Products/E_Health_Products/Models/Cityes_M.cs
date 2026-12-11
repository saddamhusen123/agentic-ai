using System.ComponentModel.DataAnnotations;

namespace E_Health_Products.Models
{
    public class Cityes_M
    {
        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
    }
}
