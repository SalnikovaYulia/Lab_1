using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_1.Models
{
    internal class Manufacturing
    {
        [Key]
        public int Manufacturing_Id { get; set; }
        public int Product_Id { get; set; }
        public DateTime Release_Date { get; set; }
        public int Batch_Quantity { get; set; }            
    }
}
