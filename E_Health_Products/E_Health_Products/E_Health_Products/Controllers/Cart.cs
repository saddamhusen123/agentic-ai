using E_Health_Products.Data;
using E_Health_Products.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Razorpay.Api;
using Newtonsoft.Json;
using System.Text;
namespace E_Health_Products.Controllers
{
    public class Cart : Controller
    {

        Employee_DAL db = new Employee_DAL();
        public IActionResult BuyNow(int productId, int quantity)
        {

            Employee_DAL db = new Employee_DAL();
            // Retrieve product details from the database
            var product = db.GetSliderItems().FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                TempData["Error"] = "The product you are trying to buy does not exist.";
                return RedirectToAction("Index", "Home");
            }

            // Retrieve or initialize the cart from the session
            List<CartItem> cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();


            // Check if the product is already in the cart
            var existingCartItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductURL = product.ImageUrl,
                    ProductName = product.Title,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            // Save the updated cart back to the session
            HttpContext.Session.Set("Cart", cart);

            // Redirect to the Cart page
            return RedirectToAction("Index", "Cart");
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }
        [HttpPost]
        public IActionResult UpdateQuantity(Dictionary<int, int> quantities)
        {
            var cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Loop through the cart and update quantities
            foreach (var item in cart)
            {
                if (quantities.ContainsKey(item.ProductId))
                {
                    item.Quantity = quantities[item.ProductId]; // Update the quantity for the product
                }
            }

            // Save the updated cart back to the session
            HttpContext.Session.Set("Cart", cart);

            // Redirect to the cart page to see the updated cart
            return RedirectToAction("Index");
        }
        public IActionResult DeleteProduct(int productId)
        {
            // Get the cart from the session
            List<CartItem> cart = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Find and remove the item with the given ProductId
            var itemToRemove = cart.FirstOrDefault(x => x.ProductId == productId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove); // Remove the product from the cart
            }

            // Save the updated cart back to the session
            HttpContext.Session.Set("Cart", cart);

            // Redirect back to the cart page
            return RedirectToAction("Index"); // or "Cart" action if you have a separate cart page
        }
        // Action to display the checkout page
        public IActionResult Checkout()
        {

            // Get the cart items and prepare for checkout
            List<CartItem> cartItems = HttpContext.Session.Get<List<CartItem>>("Cart") ?? new List<CartItem>();

            //var cartItems = _cartService.ge(); // Retrieve cart items
            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Default", "Employee"); // Redirect to home if cart is empty
            }

            var totalAmount = cartItems.Sum(item => item.Price * item.Quantity); // Calculate total

            // Pass cart details to the view
            var checkoutModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                TotalAmount = totalAmount
            };

            return View(checkoutModel);
        }
        // Action to process checkout (finalize order)
        [HttpPost]

        public IActionResult ProcessCheckout(CheckoutViewModel model)
        {
            if (model == null || model.CartItems == null || !model.CartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToAction("Default", "Employee");
            }

            decimal calculatedTotal = model.CartItems.Sum(item => item.Price * item.Quantity);
            if (calculatedTotal != model.TotalAmount)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your order. Please try again.";
                return RedirectToAction("Checkout");
            }

            var client = new Razorpay.Api.RazorpayClient("rzp_test_mpvksD8JuRLQxD", "ohLizRheKqpG19l5jCJcVtam");
            var options = new Dictionary<string, object>
    {
        { "amount", (int)(model.TotalAmount * 100) }, // Convert to paise
        { "currency", "INR" },
        { "receipt", Guid.NewGuid().ToString() }
    };

            var order = client.Order.Create(options);

            // Store as a string to avoid serialization issues
            TempData["order"] = order["id"].ToString();
            TempData["totalamount"] = model.TotalAmount.ToString();
            var orderId1 = db.CreateOrder(model.CartItems, model.TotalAmount);
            var order2 = db.GetOrder(orderId1);
            TempData["order2"] = order2.Id;
            TempData["order3"] = order2.Id;

            HttpContext.Session.SetString("orderid", order2.Id.ToString());
            HttpContext.Session.GetString("orderid");
           

            return RedirectToAction("AddshippingAddress", "Login");
        }
        public IActionResult payment()
        {

            return View();
        }
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult ConfirmPayment([FromBody] PaymentConfirmationModel paymentConfirmation)
        {
            if (paymentConfirmation != null && !string.IsNullOrEmpty(paymentConfirmation.PaymentId))
            {
                HttpContext.Session.Remove("Cart");

                // Use direct conversion if PaymentConfirmationModel.OrderId is string
                // int orderId = Convert.ToInt32(paymentConfirmation.OrderId);
                // Otherwise, if it's already an integer:
                var orderId = paymentConfirmation.OrderId;
                int orderId1 = Convert.ToInt32(orderId);
                var order = db.GetOrder(orderId1);
                TempData["orderid"] = order.Id;
                TempData["Date"] = order.OrderDate.ToString();
                TempData["totalamount"] = order.TotalAmount.ToString();

                var data = db.GetOrderDetails(orderId.ToString());
                TempData["ordersdetails"] = data;

                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Payment confirmation failed" });
        }
        public IActionResult OrderConfirmation()
        {
            var data = TempData["ordersdetails"].ToString();
            return View(data);
        }
        [HttpPost]
        public IActionResult InsertOrderDetails([FromBody] OrderDetails orderDetails)
        {
            if (orderDetails == null)
            {
                return BadRequest("Invalid order details.");
            }

            try
            {
                db.InsertOrderDetails(orderDetails);   
                return Ok(new { message = "Order details inserted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}
