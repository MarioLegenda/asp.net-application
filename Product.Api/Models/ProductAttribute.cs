using System.Text.Json.Serialization;

namespace Product.Api.Models
{
    public class ProductAttribute
    {
        public int Id {set; get;}
        public string Name {set; get;}

        public int ProductId { get; set; }
        [JsonIgnore]
        public Product Product { get; set; }
    }
}