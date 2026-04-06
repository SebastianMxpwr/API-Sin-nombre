using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationalManagement.ViewModels.Product
{
    public class ProductViewModel
    {
        public string IdProduct { get; set; }
        public decimal Price { get; set; }
        public int PercentageDiscount { get; set; }
        public string NameProduct { get; set; }
        public string DescriptionProduct { get; set; }
        public string ArrayPathPhotos { get; set; }
        public decimal PriceAdjusted { get; set; }
    }


    public class ProductCreateViewModel
    {
        public decimal Price { get; set; }
        public int PercentageDiscount { get; set; }
        public string NameProduct { get; set; }
        public string DescriptionProduct { get; set; }
        public string ArrayPathPhotos { get; set; }
    }
     public class ProductUpdateViewModel
    {
        public string IdProduct { get; set; }
        public decimal Price { get; set; }
        public int PercentageDiscount { get; set; }
        public string NameProduct { get; set; }
        public string DescriptionProduct { get; set; }
        public string ArrayPathPhotos { get; set; }
    }
}
