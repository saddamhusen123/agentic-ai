using System.ComponentModel.DataAnnotations;

namespace E_Health_Products.Models
{
    public class Country_M
    {
        [Key]
        public int CountryId { get; set; }

        public string CountryName { get; set; }
    }
}
