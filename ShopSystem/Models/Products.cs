using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ShopSystem.Models
{
    public class Products
    {
        [Key]
       public Guid productId { get; set; }
        [Required]
        public int NumberofProduct { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Price { get; set; }
        [JsonIgnore]
        public ICollection<Transaction>? Transactions { get; set; }
    }
}
