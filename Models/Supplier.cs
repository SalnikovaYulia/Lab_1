using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lab_1.Models
{
    internal class Supplier
    {
        [Key]
        public int Supplier_Id { get; set; }
        public string Supplier_Name { get; set; }
        public string City { get; set; }
        public List<Delivery> Deliveries { get; set; }
    }
}
