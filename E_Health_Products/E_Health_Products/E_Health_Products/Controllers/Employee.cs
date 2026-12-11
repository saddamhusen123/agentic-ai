using Microsoft.AspNetCore.Mvc;
using E_Health_Products.Data;
using E_Health_Products.Models;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
//using Mono.TextTemplating;
using System.Drawing;
using System.Net.Mail;
using System.Net;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Cryptography;
using NuGet.Common;
using System.Runtime.CompilerServices;
namespace E_Health_Products.Controllers
{
    public class Employee : Controller
    {
        private readonly Employee_DAL _DAL;
        private object connectionString;
        Employee_DAL con = new Employee_DAL();

        public Employee(Employee_DAL dAL)
        {
            _DAL = dAL;
            connectionString = dAL;
        }

        public IActionResult Index()
        {
            List<tbl_employee> employees = new List<tbl_employee>();
            try
            {
                employees = _DAL.Getall();

            }
            catch (Exception ex)
            {


            }
            return View(employees);

        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(tbl_employee employee)
        {
            if (!ModelState.IsValid)
            {
                if (employee.ImageFileUpload != null)
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/IMAGE", employee.ImageFileUpload.FileName);
                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        employee.ImageFileUpload.CopyTo(stream);
                    }
                    employee.ImageFile = "/IMAGE/" + employee.ImageFileUpload.FileName;
                }

                if (employee.DocfileUpload != null)
                {
                    var docPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Docs", employee.DocfileUpload.FileName);
                    using (var stream = new FileStream(docPath, FileMode.Create))
                    {
                        employee.DocfileUpload.CopyTo(stream);
                    }
                    employee.Docfile = "/Docs/" + employee.DocfileUpload.FileName;
                }

                if (_DAL.insert(employee))
                {
                    TempData["message"] = "Record added successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["message1"] = "Record not added successfully";
                }
            }
            return View(employee);
        }



        public IActionResult Update(int? id)
        {
            var emp = _DAL.Getall().Where(x => x.UserId == id).FirstOrDefault();

            // Here you would typically populate dropdown options from your database or some other source.
            var countries = _DAL.GetCountry(); // Example method to get countries from your database
            var states = _DAL.GetState(); // Example method to get states from your database
            var cities = _DAL.Getcites(); // Example method to get cities from your database
            ViewBag.countries = countries.Select(c => new SelectListItem { Value = c.CountryId.ToString(), Text = c.CountryName }).ToList();
            ViewBag.States = states.Select(s => new SelectListItem { Value = s.StateId.ToString(), Text = s.StateName }).ToList();
            ViewBag.Cities = cities.Select(c => new SelectListItem { Value = c.StateId.ToString(), Text = c.CityName }).ToList();

            if (emp != null)
            {
                ViewBag.ImagePath = emp.ImageFile; // Assuming emp.ImageFile holds the path or filename of the image
                ViewBag.DocFilePath = emp.Docfile; // Assuming emp.Docfile holds the path or filename of the document
            }



            return View(emp);
        }
        [HttpPost]
        public IActionResult Update(int id, tbl_employee employee, string Gender)
        {
            if (id != employee.UserId)
            {
                TempData["MessageUpdate"] = "No Record Found";
                return RedirectToAction("Index");
            }

            var existingEmployee = _DAL.Getall().FirstOrDefault(x => x.UserId == id);
            if (existingEmployee == null)
            {
                TempData["MessageUpdate"] = "No Record Found";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                // Handle image file upload
                if (employee.ImageFileUpload != null && employee.ImageFileUpload.Length > 0)
                {
                    // Construct old image path
                    var oldImageFileName = existingEmployee.ImageFile;
                    if (!string.IsNullOrEmpty(oldImageFileName))
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/IMAGE", oldImageFileName);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            try
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                            catch (Exception ex)
                            {
                                // Log exception or handle it as needed
                                TempData["ErrorMessage"] = $"Error deleting old image file: {ex.Message}";
                                return View(employee); // Return view or handle as appropriate
                            }
                        }
                    }

                    // Construct new image path
                    var newImageFileName = Path.GetFileName(employee.ImageFileUpload.FileName);
                    var newImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/IMAGE", newImageFileName);

                    try
                    {
                        // Save new image file
                        using (var stream = new FileStream(newImagePath, FileMode.Create))
                        {
                            employee.ImageFileUpload.CopyTo(stream);
                        }

                        // Update the existing employee's image file name
                        existingEmployee.ImageFile = newImageFileName;
                    }
                    catch (Exception ex)
                    {
                        // Log exception or handle it as needed
                        TempData["ErrorMessage"] = $"Error uploading new image file: {ex.Message}";
                        return View(employee); // Return view or handle as appropriate
                    }
                }

                // Handle document file upload
                if (employee.DocfileUpload != null && employee.DocfileUpload.Length > 0)
                {
                    var oldDocPath = Path.Combine("wwwroot/docs", existingEmployee.Docfile);
                    if (System.IO.File.Exists(oldDocPath))
                    {
                        System.IO.File.Delete(oldDocPath);
                    }

                    var newDocPath = Path.Combine("wwwroot/docs", Path.GetFileName(employee.DocfileUpload.FileName));
                    using (var stream = new FileStream(newDocPath, FileMode.Create))
                    {
                        employee.DocfileUpload.CopyTo(stream);
                    }
                    existingEmployee.Docfile = Path.GetFileName(employee.DocfileUpload.FileName);
                }

                // Update other fields, including Gender
                existingEmployee.Gender = Gender;

                // Save changes to the database
                _DAL.Update(existingEmployee);
                TempData["MessageUpdate"] = "Record Updated Successfully";
                ModelState.Clear();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["MessageUpdate"] = "Record Not Updated Successfully";
            }

            return View(employee);
        }
        public IActionResult Delete(int? id)
        {
            try
            {
                var emp = _DAL.Getall().Where(x => x.UserId == id).FirstOrDefault();
                return View(emp);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id != null)
            {
                var emp = _DAL.Delete(id);
                TempData["msgdelete"] = "Recore is deleted Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["msgdelete1"] = "Recore is Not deleted Successfully";
            }

            return View();
        }
        public IActionResult Details(int? id)
        {
            var emp = _DAL.Getall().Where(x => x.UserId == id).FirstOrDefault();
            return View(emp);
        }
        public IActionResult Country()
        {
            var data = _DAL.GetCountry();
            return Json(data);
        }
        public IActionResult state(int id)
        {
            var sdata = _DAL.GetState().Where(m => m.CountryId == id).ToList();
            return Json(sdata);
        }
        public IActionResult city(int id)
        {
            var cdata = _DAL.Getcites().Where(m => m.StateId == id).ToList();

            return Json(cdata);
        }
        public IActionResult Default()
        {
            var sliderItems = _DAL.GetSliderItems();
            return View(sliderItems);
        }
        public IActionResult SingUp()
        {

            return View();
        }
        [HttpPost]
        public IActionResult SingUp(tbl_employee emp)
        {

            if (!ModelState.IsValid)
            {
                _DAL.insert(emp);
                TempData["massage"] = "Record Add Successfully";
                return RedirectToAction("LoginNew");
            }
            else
            {
                TempData["Massage1"] = "Record Not Successfully";
            }
            return View(emp);
        }
        public IActionResult Login()
        {

            return View();
        }
        public IActionResult LoginNew()
        {

            return View();
        }
        [HttpPost]
        public IActionResult LoginNew(User_login log1)
        {

            if (ModelState.IsValid)
            {
                bool result = _DAL.login(log1);
                if (result)
                {
                    TempData["login"] = "Successfully Logged in";
                    HttpContext.Session.SetString("Username", log1.Email);
                    TempData["ses"] = HttpContext.Session.GetString("Username");
                    var username = TempData["ses"].ToString();
                    TempData.Keep("ses");
                    ModelState.Clear();
                    return RedirectToAction("Default");

                }
                else
                {
                    TempData["login1"] = "Invalid Email or Password";
                    ModelState.Clear();
                    return RedirectToAction("LoginNew");


                }
            }
            else
            {
                TempData["Massage1"] = "Enter The Field";
                ModelState.Clear();
            }
            return View(log1);
        }
        public IActionResult AddProducts()
        {

            return View();
        }
        [HttpPost]
        public IActionResult AddProducts(AddProducts addproduct)
        {
            if (!ModelState.IsValid)
            {
                if (addproduct.ImageFileUpload != null)
                {
                    var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/IMAGE", addproduct.ImageFileUpload.FileName);
                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        addproduct.ImageFileUpload.CopyTo(stream);
                    }
                    addproduct.ImageUrl = "/IMAGE/" + addproduct.ImageFileUpload.FileName;
                }
                if (_DAL.Add_Ptoduct(addproduct))
                {
                    TempData["msgpro"] = "Products added successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["msgpro1"] = "Products not added successfully";
                }

            }
            return View();

        }
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {

            // Check if email exists in the database
            var user = await con.GetUserByEmailAsync(email);

            if (user != null)
             {
                // Generate reset token
                var resetToken = Guid.NewGuid().ToString();

                // Store token and timestamp in the database
                await con.SavePasswordResetTokenAsync(user.UserId, resetToken,email);

                // Generate reset link
                //var resetLink = Url.Action("ResetPassword", "Employee", new { token = resetToken, email = user.Email }, Request.Scheme);
                string resetLink = "https://localhost:7148/Employee/ResetPassword?token=" + resetToken + "&email=" + email;

                // Send the email
                await con.SendPasswordResetEmailAsync(user.Email, resetLink);

                // Show confirmation to the user
                TempData["sentmail"] = "Password reset link has been sent to your email.";
            }
            else
            {
                ViewBag.Message = "Email not found.";
            }

            return View();
        }

        public IActionResult ResetPassword(string token, string email)
        {
            // Check if the token and email are valid
            if (con.IsValidResetToken(token, email))
            {
                // Show the reset password form
                ViewBag.Token = token;
                ViewBag.Email = email;
                return View();
            }

            return RedirectToAction("Error");
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string email, string newPassword)
        {
            if (con.IsValidResetToken(token, email))
            {
                // Hash the new password
                var hashedPassword = con.HashPassword(newPassword);

                // Update password in the database
                await con.UpdatePasswordAsync(email, newPassword);

                TempData["resetP"] = "Password has been successfully reset.";
                return RedirectToAction("LoginNew");
            }
            else
            {
                ViewBag.Message = "Invalid or expired token.";
            }

            return View();
        }
        public IActionResult Productdetails(int id)
        {
            var product = _DAL.GetSliderItems().FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
    
}
