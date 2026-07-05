using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ShopSystem.Models
{
    public class Persons
    {
        [Key]
        public Guid PersonId { get; set; }
        [Required]

        public string Name { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string  Address { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        [JsonIgnore]
        public string? PasswordHash { get; set; }
        [JsonIgnore]
        
        public ICollection<Transaction>? transactions { get; set; } 
    }
}
