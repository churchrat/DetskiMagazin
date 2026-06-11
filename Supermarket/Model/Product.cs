using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supermarket.Model
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Desc { get; set; }
        public decimal Price { get; set; }
        public string Size { get; set; }
        public Genders Gender { get; set; }
        public int TypeId { get; set; }//FK
        public ProductType ProductTypes { get; set; }
    }
    public enum Genders
    {
        Male,
        Female
    }
}
