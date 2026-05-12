using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_1.Models
{
    internal class Delivery
    {
        [Key]
        public int Delivery_Id { get; set; }
        public DateTime Delivery_Date { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
        public int Supplier_Id { get; set; }
        public int Component_Id { get; set; }
    }
}
