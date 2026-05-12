using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Lab_1.Models
{
    internal class Specification
    {
        [Key]
        public int Specification_Id { get; set; }
        public int Quantity_Per_Product { get; set; }
        public int Component_Id { get; set; }
    }
}
