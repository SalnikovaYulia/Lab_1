using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lab_1.Models
{
    internal class Buyer
    {
        [Key]
        public int Buyer_Id { get; set; }
        public string Buyer_Name { get; set; }
        public string City { get; set; }
        public List<Sale> Sales { get; set; }
    }
}
