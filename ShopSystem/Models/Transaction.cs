using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ShopSystem.Models
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        
        public Guid PersonId {  get; set; }
        [JsonIgnore]
        public Persons? Persons { get; set; }
        [JsonIgnore]

        public Products? Products { get; set; }
        public Guid productId {  get; set; }
    }
}
