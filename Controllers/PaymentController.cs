using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using RazerPaymentTest.Models;

namespace RazerPaymentTest.Controllers
{
    public class PaymentController : Controller
    {
        // Replace with your Razorpay Key ID and Secret
        private const string key = "rzp_test_LiYCxYOgcWvWrn";
        private const string secret = "fSrhmBV96n1LSyaCRXs3nnf6";

        public ActionResult CreateOrder()
        {
            RazorpayClient client = new RazorpayClient(key, secret);

            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", 50000); // Amount in paise = ₹500
            options.Add("currency", "INR");
            options.Add("receipt", "order_rcptid_11");
            options.Add("payment_capture", 1); // Auto-capture

            Order order = client.Order.Create(options);

            var model = new RazorpayOrderModel
            {
                OrderId = order["id"].ToString(),
                Key = key,
                Amount = "50000",
                Currency = "INR"
            };

            return View(model);
        }

        public ActionResult Success(string paymentId)
        {
            ViewBag.PaymentId = paymentId;
            return View();
        }
    }
}
