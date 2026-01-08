namespace Product.Api.Models
{
    public class Product
    {
        public int Id {set; get;}
        public string Name {set; get;}

        public List<ProductAttribute> Attributes { get; set; } = new();
    }
}