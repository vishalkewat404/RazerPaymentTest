using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RazerPaymentTest.Models
{
    public class RazorpayOrderModel
    {
        public string OrderId { get; set; }
        public string Key { get; set; }
        public string Amount { get; set; }
        public string Currency { get; set; }
    }
}