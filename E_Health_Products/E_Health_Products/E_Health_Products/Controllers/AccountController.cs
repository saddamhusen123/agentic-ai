using Microsoft.AspNetCore.Mvc;

namespace E_Health_Products.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                // Handle invalid or missing token/email
                return RedirectToAction("Error", "Home");
            }
            ViewBag.Token = token;
            ViewBag.Email = email;
            return View();
            // Verify token and email here (perhaps check database for validity)
            // If valid, display the reset password form
            // You can pass the token and email to the view if needed
            return View();
        }
        [HttpPost]
        public IActionResult ResetPassword(string token, string email, string newPassword)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(newPassword))
            {
                return RedirectToAction("ResetPassword", "Employee");
            }

            // Verify token and email here (perhaps check against a database)
            // Reset the password for the user with the provided email
            // Example: _userService.ResetPassword(email, newPassword, token);

            return RedirectToAction("LoginNew", "Employee"); // Redirect to login page after password reset
        }
    }
}
