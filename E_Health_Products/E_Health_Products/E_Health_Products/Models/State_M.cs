using System.ComponentModel.DataAnnotations;

namespace E_Health_Products.Models
{
    public class State_M
    {
        [Key]
        public int StateId { get; set; }

        public string StateName { get; set; }
        public int CountryId { get; set; }
    }
}
