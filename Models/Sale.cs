using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_1.Models
{
    internal class Sale
    {
        [Key]
        public int Sale_Id { get; set; }
        public DateTime Sale_Date { get; set; }
        public int SalePrice_Id { get; set; }
        public int Quantity { get; set; }
        public int Buyer_Id { get; set; }
        public int Product_Id { get; set; }
    }
}
