using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Model
{
    internal class ProductsContext:DbContext
    {
        public ProductsContext() : base("ProductsContext")
        {

        }
        public DbSet<Product> products { get; set; }
        public DbSet<ProductType> productTypes { get; set; }
    }
}
