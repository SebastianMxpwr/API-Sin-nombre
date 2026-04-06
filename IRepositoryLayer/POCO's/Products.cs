using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepositoryLayer.POCO_s
{
    public class Products
    {
        public string IdProduct { get; set; }
        public decimal Price { get; set; }
        public int PercentageDiscount { get; set; }
        public string NameProduct { get; set; }
        public string DescriptionProduct { get; set; }
        public string ArrayPathPhotos { get; set; }

    }
}
