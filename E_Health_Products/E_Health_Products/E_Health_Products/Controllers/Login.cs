using E_Health_Products.Data;
using E_Health_Products.Models;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;

namespace E_Health_Products.Controllers
{
    public class Login : Controller
    { Employee_DAL db=new Employee_DAL();   
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Logout()
        {

            // Clear session data (specifically "Username")
            HttpContext.Session.Remove("Username");

            // Redirect to Login page after logging out
            return RedirectToAction("LoginNew", "Employee");
        }

        public IActionResult AddshippingAddress()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddshippingAddress(ShippingAddress shipping)
        {
            if (!ModelState.IsValid)
            {
                bool isSaved = await db.SaveAddressAsync(shipping);
                if (isSaved)
                {
                    TempData["Message"] = "Address saved successfully!";
                    return Json(new { success = true });
                    //return RedirectToAction("Index"); // Redirect to a list or home page
                  
                }
                
                else
                {
                    ModelState.AddModelError("", "Failed to save the address. Try again.");
                }
            }
            return View();
        }
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(tbl_employee emp)
        {

            if (!ModelState.IsValid)
            {
                db.insert(emp);
                TempData["massage"] = "Record Add Successfully";
                return RedirectToAction("LoginNew","Employee");
            }
            else
            {
                TempData["Massage1"] = "Record Not Successfully";
            }
            return View(emp);
        }
        public IActionResult billingaddress(string email)
        {
            var addresses = db.GetallBillinassress(email).ToList();
            return Json(addresses); // Return addresses as a JSON response
        }
        public IActionResult GetShippingAddress()
        {
            var Orderid = HttpContext.Session.GetString("orderid"); // Use Peek to retain TempData
            var shippaddress = db.GetShippingAddress(Orderid).ToList();
            return Json(shippaddress); // Return addresses as a JSON response
        }
        [HttpPost]
        public IActionResult EditShippingAddress([FromForm] ShippingAddress model, int id, string email)
        {
            try
            {
                bool success = db.ShippingAddressUpdate(model, id);

                if (success)
                {
                    return Json(new { success = true, message = "Address updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update address." });
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error: {ex.Message}");
                return Json(new { success = false, message = "An error occurred while updating the address." });
            }
        }
        [HttpPost]
        public ActionResult DeleteShippingAddress(int id)
        {
            try
            {
                // Assuming you have a service or repository to handle the deletion logic
                bool isDeleted = db.DeleteAddress(id);

                if (isDeleted)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Address not found." });
                }
            }
            catch (Exception ex)
            {
                // Log the error if needed
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}

