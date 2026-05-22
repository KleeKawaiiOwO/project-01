using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DreamySweets.Models
{
    public class VoucherModel
    {
        public int VoucherId { get; set; }
        public string VoucherCode { get; set; }
        public decimal DiscountValue { get; set; }
        public bool IsPercent { get; set; }
        public Nullable<decimal> MaxDiscountAmount { get; set; }
        public Nullable<decimal> MinAmount { get; set; }
        public System.DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public System.DateTime UpdatedAt { get; set; }
    }
}