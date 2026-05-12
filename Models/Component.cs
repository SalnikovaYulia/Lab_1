using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lab_1.Models
{
    internal class Component
    {
        [Key]
        public int Component_Id { get; set; }
        public string Part_Name { get; set; }
        public string Material { get; set; }
        public int Part_Weight { get; set; }
        public List<Specification> Specifications { get; set; }
        public List<Delivery> Deliveries { get; set; }
    }
}
