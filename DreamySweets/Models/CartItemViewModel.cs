using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DreamySweets.Models
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string MainImage { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        public string Note { get; set; }
        public string Category { get; set; }
    }
}