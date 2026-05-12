using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lab_1.Models
{
    internal class Product
    {
        [Key]
        public int Product_Id { get; set; }
        public string Product_Name { get; set; }
        public int Product_Weight { get; set; }
        public List<Sale> Sales { get; set; }
        public List<Manufacturing> Manufacturings { get; set; }
        public List<Specification> Specifications { get; set; }
    }
}
