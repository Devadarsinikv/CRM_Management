using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_Management.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string Brand { get; set; }

        [Required]
        public string Model { get; set; }

        [Required]
        public string VehicleType { get; set; }

        [Required]
        public int Price { get; set; }

        [Required]
        public string Availability { get; set; }

        [NotMapped]
        public string DisplayName
        {
            get
            {
                return Brand + " - " + Model;
            }
        }


    }
}
 

