using System.Collections;
using System.Collections.Generic;

namespace Supermarket.Model
{
    public class ProductType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public ICollection<Product> Products { get; set;}
    }
}