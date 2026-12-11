using System;
using E_Health_Products.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Text.Json;
namespace E_Health_Products.Data
{
    public class Employee_DAL
    {
        SqlConnection _con = null;
        SqlCommand _cmd = null;
        public static IConfiguration configuration { get; set; }

        private string GetConnectionstring()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            configuration = builder.Build();
            return configuration.GetConnectionString("dbcs");
        }
        public List<tbl_employee> Getall()
        {
            List<tbl_employee> _Employees = new List<tbl_employee>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Get_Data]";
                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    tbl_employee employee = new tbl_employee();
                    employee.UserId = Convert.ToInt32(dr["UserId"]);
                    employee.Username = dr["Username"].ToString();
                    employee.City = dr["City"].ToString();
                    employee.Email = dr["Email"].ToString();
                    employee.State = dr["State"].ToString();
                    employee.Country = dr["Country"].ToString();
                    employee.Gender = dr["Gender"].ToString();
                    employee.Address1 = dr["Address1"].ToString();
                    employee.Address2 = dr["Address2"].ToString();
                    employee.MobileNo = dr["MobileNo"].ToString();
                    employee.Postalcode = dr["Postalcode"].ToString();
                    employee.MaritalStatus = dr["MaritalStatus"].ToString();
                    employee.ImageFile = dr["ImageFile"] != DBNull.Value ? dr["ImageFile"].ToString() : null;
                    employee.Docfile = dr["Docfile"] != DBNull.Value ? dr["Docfile"].ToString() : null;

                    _Employees.Add(employee);

                }
                _con.Close();

            }
            return _Employees;
        }
        public List<tbl_employee> GetallBillinassress(string email)
        {
            List<tbl_employee> _Employees = new List<tbl_employee>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Get_Data_Billing_Address]";

                // Add the email parameter
                _cmd.Parameters.AddWithValue("@Email", email);

                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    tbl_employee employee = new tbl_employee();
                    employee.UserId = Convert.ToInt32(dr["UserId"]);
                    employee.Username = dr["Username"].ToString();
                    employee.City = dr["City"].ToString();
                    employee.Email = dr["Email"].ToString();
                    employee.State = dr["State"].ToString();
                    employee.Country = dr["Country"].ToString();
                    employee.Gender = dr["Gender"].ToString();
                    employee.Address1 = dr["Address1"].ToString();
                    employee.Address2 = dr["Address2"].ToString();
                    employee.MobileNo = dr["MobileNo"].ToString();
                    employee.Postalcode = dr["Postalcode"].ToString();
                    employee.MaritalStatus = dr["MaritalStatus"].ToString();
                    employee.ImageFile = dr["ImageFile"] != DBNull.Value ? dr["ImageFile"].ToString() : null;
                    employee.Docfile = dr["Docfile"] != DBNull.Value ? dr["Docfile"].ToString() : null;

                    _Employees.Add(employee);
                }
                _con.Close();
            }
            return _Employees;
        }
        public bool insert(tbl_employee employee)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Add_emp]";
                _cmd.Parameters.AddWithValue("@Username", employee.Username);
                _cmd.Parameters.AddWithValue("@City", employee.City);
                _cmd.Parameters.AddWithValue("@Email", employee.Email);
                _cmd.Parameters.AddWithValue("@State", employee.State);
                _cmd.Parameters.AddWithValue("@Country", employee.Country);
                _cmd.Parameters.AddWithValue("@Gender", employee.Gender);
                _cmd.Parameters.AddWithValue("@MaritalStatus", employee.MaritalStatus);
                _cmd.Parameters.AddWithValue("@Pwd", employee.Pwd);
                _cmd.Parameters.AddWithValue("@Confirmpwd", employee.Confirmpwd);
                _cmd.Parameters.AddWithValue("@Address1", employee.Address1);
                _cmd.Parameters.AddWithValue("@Address2", employee.Address2);
                _cmd.Parameters.AddWithValue("@MobileNo", employee.MobileNo);
                _cmd.Parameters.AddWithValue("@Postalcode", employee.Postalcode);
                _cmd.Parameters.AddWithValue("@ImageFile", employee.ImageFile ?? (object)DBNull.Value);
                _cmd.Parameters.AddWithValue("@Docfile", employee.Docfile ?? (object)DBNull.Value);

                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }
        public bool Update(tbl_employee employee)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Update_emp]";
                _cmd.Parameters.AddWithValue("@UserId", employee.UserId);
                _cmd.Parameters.AddWithValue("@Username", employee.Username);
                _cmd.Parameters.AddWithValue("@City", employee.City);
                _cmd.Parameters.AddWithValue("@Email", employee.Email);
                _cmd.Parameters.AddWithValue("@State", employee.State);
                _cmd.Parameters.AddWithValue("@Country", employee.Country);
                _cmd.Parameters.AddWithValue("@Gender", employee.Gender);
                _cmd.Parameters.AddWithValue("@MaritalStatus", employee.MaritalStatus);

                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }
        public bool Delete(int? id)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Delete_Data]";
                _cmd.Parameters.AddWithValue("@UserId", id);
                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }
        public List<Country_M> GetCountry()
        {
            List<Country_M> _counties = new List<Country_M>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "Country";
                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    Country_M conty = new Country_M();
                    conty.CountryId = Convert.ToInt32(dr["CountryId"]);
                    conty.CountryName = dr["CountryName"].ToString();

                    _counties.Add(conty);

                }
                _con.Close();

            }
            return _counties;
        }
        public List<State_M> GetState()
        {
            List<State_M> _states = new List<State_M>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "sp_State";
                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    State_M ste = new State_M();
                    ste.StateId = Convert.ToInt32(dr["StateId"]);
                    ste.StateName = dr["StateName"].ToString();
                    ste.CountryId = Convert.ToInt32(dr["CountryId"]);

                    _states.Add(ste);

                }
                _con.Close();

            }
            return _states;
        }
        public List<Cityes_M> Getcites()
        {
            List<Cityes_M> _citese = new List<Cityes_M>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "sp_Citis";
                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    Cityes_M cte = new Cityes_M();
                    cte.CityId = Convert.ToInt32(dr["CityId"]);
                    cte.CityName = dr["CityName"].ToString();
                    cte.StateId = Convert.ToInt32(dr["StateId"]);

                    _citese.Add(cte);

                }
                _con.Close();

            }
            return _citese;
        }
        public bool login(User_login log)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "sp_Login";
                _cmd.Parameters.AddWithValue("@Email", log.Email);
                _cmd.Parameters.AddWithValue("@pws", log.Password);

                // Adding output parameter to capture the result
                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int);
                resultParam.Direction = ParameterDirection.Output;
                _cmd.Parameters.Add(resultParam);

                _con.Open();
                _cmd.ExecuteNonQuery();
                _con.Close();

                // Check the value of the output parameter
                int result = Convert.ToInt32(resultParam.Value);

                if (result > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public List<SliderItem> GetSliderItems()
        {
            List<SliderItem> sliderItems = new List<SliderItem>();

            using (_con = new SqlConnection(GetConnectionstring()))
            {
                string query = "SELECT Id, Title, ImageUrl, ItemWeight, Discreption, Price FROM SliderItems";
                SqlCommand command = new SqlCommand(query, _con);

                _con.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    sliderItems.Add(new SliderItem
                    {
                        Id = reader.GetInt32(0), // Integer ID
                        Title = reader.GetString(1), // Title
                        ImageUrl = reader.GetString(2), // ImageUrl
                        ItemWeight = reader.GetDouble(3), // Use GetDouble for ItemWeight (if it's a numeric column like DOUBLE)
                        Discreption = reader.GetString(4), // Discreption
                        Price = reader.GetInt32(5) // Use GetDecimal for Price (if it's a numeric column like DECIMAL or MONEY)

                    });
                }
            }

            return sliderItems;
        }
        public bool Add_Ptoduct(AddProducts addprod)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[AddProduct]";
                _cmd.Parameters.AddWithValue("@Title", addprod.Title);
                _cmd.Parameters.AddWithValue("@ImageUrl", addprod.ImageUrl);
                _cmd.Parameters.AddWithValue("@Discreption", addprod.Discreption);
                _cmd.Parameters.AddWithValue("@Price", addprod.Price);
                _cmd.Parameters.AddWithValue("@Quantity", addprod.Quantity);
                _cmd.Parameters.AddWithValue("@ItemWeight", addprod.ItemWeight);

                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }
        public async Task<tbl_employee> GetUserByEmailAsync(string email)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_employee WHERE Email = @Email", _con);
                cmd.Parameters.AddWithValue("@Email", email);

                _con.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (reader.Read())
                {
                    return new tbl_employee
                    {
                        UserId = reader.GetInt32("UserId"),
                        Email = reader.GetString("Email"),
                        // Map other fields as necessary
                    };
                }

                return null;
            }
        }
        public async Task SavePasswordResetTokenAsync(int userId, string token,string email)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO PasswordResetTokens (UserId, Token, ExpiryDate,Email) VALUES (@UserId, @Token, @ExpiryDate,@email)", _con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@ExpiryDate", DateTime.Now.AddHours(24));  // Token valid for 24 hours

                _con.Open();
                await cmd.ExecuteNonQueryAsync();
            }
        }
        public bool IsValidResetToken(string token, string email)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM PasswordResetTokens WHERE Token = @Token AND Email = @Email AND ExpiryDate > @CurrentDate", _con);
                cmd.Parameters.AddWithValue("@Token", token);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@CurrentDate", DateTime.Now);

                _con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                return reader.HasRows;
            }
        }
        public async Task UpdatePasswordAsync(string email, string hashedPassword)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                SqlCommand cmd = new SqlCommand("UPDATE tbl_employee SET Pwd = @PasswordHash,Confirmpwd= @PasswordHash WHERE Email = @Email", _con);
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                cmd.Parameters.AddWithValue("@Email", email);

                _con.Open();
                await cmd.ExecuteNonQueryAsync();
            }
        }
        public string HashPassword(string password)
        {
            // Implement password hashing logic here
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
        public async Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            // Set the security protocol to ensure that TLS 1.2 is used
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Ensure the reset link is not null or empty before including it in the body
            if (string.IsNullOrEmpty(resetLink))
            {
                throw new ArgumentException("Reset link cannot be null or empty.");

            }

            // Wrap the SmtpClient in a using block to ensure proper disposal
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("techugo553@gmail.com", "wsca eeiz ywro wmos"), // Use App Password if 2FA is enabled
                EnableSsl = true,
                Timeout = 30000 // Timeout of 30 seconds
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("techugo553@gmail.com"),
                Subject = "Reset Your Password",
                // Ensure the resetLink is correctly formatted in the HTML body
                Body = $"Click the link to reset your password: <a href='{resetLink}'>Reset Password'</a>",
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            try
            {
                // Send the email asynchronously
                await smtpClient.SendMailAsync(mailMessage);
                Console.WriteLine("Email sent successfully.");
           
            }
            
            catch (SmtpException smtpEx)
            {
                // Handle any SMTP-specific errors
                Console.WriteLine($"SMTP Error: {smtpEx.Message}");
                // You can log the exception here or throw it to higher layers
                throw;
            }
            catch (Exception ex)
            {
                // Handle any general exceptions
                Console.WriteLine($"General Error: {ex.Message}");
                // You can log the exception here or throw it to higher layers
                throw;
            }
            
        }
        public int CreateOrder(List<CartItem> cartItems, decimal totalAmount)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _con.Open();

                // Begin a transaction
                using (var transaction = _con.BeginTransaction())
                {
                    try
                    {
                        // Insert Order
                        var orderId = 0;
                        var insertOrderQuery = "INSERT INTO Orders (OrderDate, TotalAmount) OUTPUT INSERTED.Id VALUES (@OrderDate, @TotalAmount)";
                        using (var command = new SqlCommand(insertOrderQuery, _con, transaction))
                        {
                            command.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                            command.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            orderId = (int)command.ExecuteScalar();
                        }

                        // Insert OrderItems
                        var insertOrderItemQuery = @"
                        INSERT INTO OrderItems (OrderId, ProductId, ProductName, Price, Quantity)
                        VALUES (@OrderId, @ProductId, @ProductName, @Price, @Quantity)";
                        foreach (var item in cartItems)
                        {
                            using (var command = new SqlCommand(insertOrderItemQuery, _con, transaction))
                            {
                                command.Parameters.AddWithValue("@OrderId", orderId);
                                command.Parameters.AddWithValue("@ProductId", item.ProductId);
                                command.Parameters.AddWithValue("@ProductName", item.ProductName);
                                command.Parameters.AddWithValue("@Price", item.Price);
                                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                                command.ExecuteNonQuery();
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        return orderId;
                    }
                    catch
                    {
                        // Rollback transaction on error
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public Order GetOrder(int orderId)
        {
            var order = new Order();

            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _con.Open();

                // Retrieve order details
                var orderQuery = "SELECT Id, TotalAmount, OrderDate FROM Orders WHERE Id = @OrderId";
                using (var orderCommand = new SqlCommand(orderQuery, _con))
                {
                    orderCommand.Parameters.AddWithValue("@OrderId", orderId);
                    using (var reader = orderCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order.Id = reader.GetInt32(0);
                          
                            order.TotalAmount = reader.GetDecimal(1);
                            order.OrderDate = reader.GetDateTime(2);
                        }
                    }
                }

                // Retrieve order items
                var orderItemsQuery = @"
                SELECT ProductId, ProductName, Price, Quantity 
                FROM OrderItems 
                WHERE OrderId = @OrderId";

                using (var itemsCommand = new SqlCommand(orderItemsQuery, _con))
                {
                    itemsCommand.Parameters.AddWithValue("@OrderId", orderId);
                    using (var reader = itemsCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new OrderItem
                            {
                                ProductId = reader.GetInt32(0),
                                ProductName = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                Quantity = reader.GetInt32(3)
                            };
                             order.Items.Add(item);
                        }
                    }
                }
            }

            return order;
        }
        public async Task<bool> SaveAddressAsync(ShippingAddress address)
        {
            try
            {
                using (_con= new SqlConnection(GetConnectionstring()))
                {
                    SqlCommand command = new SqlCommand("InsertShippingAddress", _con)
                    {
                        CommandType = System.Data.CommandType.StoredProcedure
                    };

                    // Add parameters
                    command.Parameters.AddWithValue("@Name", address.Name);
                    command.Parameters.AddWithValue("@Address", address.Address);
                    command.Parameters.AddWithValue("@Country", address.Country);
                    command.Parameters.AddWithValue("@State", address.State);
                    command.Parameters.AddWithValue("@City", address.City);
                    command.Parameters.AddWithValue("@PostalCode", address.PostalCode);
                    command.Parameters.AddWithValue("@Phone", address.Phone);

                    await _con.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log the error)
                throw;
            }
        }
        public List<ShippingAddress> GetShippingAddress(string orderId)
        {
            List<ShippingAddress> Shipping = new List<ShippingAddress>();
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[Get_ShippingAddress]";

                // Add the @Orderid parameter
                _cmd.Parameters.AddWithValue("@Orderid", orderId);

                _con.Open();
                SqlDataReader dr = _cmd.ExecuteReader();
                while (dr.Read())
                {
                    ShippingAddress ship = new ShippingAddress
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = dr["Name"].ToString(),
                        City = dr["City"].ToString(),
                        State = dr["State"].ToString(),
                        Address = dr["Address"].ToString(),
                        Country = dr["Country"].ToString(),
                        PostalCode = dr["PostalCode"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Orderid = dr["Orderid"].ToString()
                    };

                    Shipping.Add(ship);
                }
                _con.Close();
            }
            return Shipping;
        }
        public bool ShippingAddressUpdate(ShippingAddress update,int id)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[ShippingAddressUpdate]";
                _cmd.Parameters.AddWithValue("@Id", update.Id);
                _cmd.Parameters.AddWithValue("@Name", update.Name);
                _cmd.Parameters.AddWithValue("@Address", update.Address);
                _cmd.Parameters.AddWithValue("@Country", update.Country);
                _cmd.Parameters.AddWithValue("@State", update.State);
                _cmd.Parameters.AddWithValue("@City", update.City);
                _cmd.Parameters.AddWithValue("@PostalCode", update.PostalCode);
                _cmd.Parameters.AddWithValue("@Phone", update.Phone);

                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }

        public bool DeleteAddress(int? id)
        {
            using (_con = new SqlConnection(GetConnectionstring()))
            {
                _cmd = _con.CreateCommand();
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.CommandText = "[DeleteShippingAddresses]";
                _cmd.Parameters.AddWithValue("@Id", id);
                _con.Open();
                int i = _cmd.ExecuteNonQuery();
                _con.Close();
                if (i > 0)
                {
                    return true;
                }
                else { return false; }
            }

        }

        public void InsertOrderDetails(OrderDetails orderDetails)
        {
           using (SqlConnection connection = new SqlConnection(GetConnectionstring()))
            {
                using (SqlCommand command = new SqlCommand("InsertOrderDetails", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", orderDetails.Name);
                   
                    if(orderDetails.Address != "") 
                    {
                        command.Parameters.AddWithValue("@Address", orderDetails.Address);
                        command.Parameters.AddWithValue("@Address1", orderDetails.Address);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Address", orderDetails.Address1);
                        command.Parameters.AddWithValue("@Address1", orderDetails.Address2);
                    }
                   // command.Parameters.AddWithValue("@Address1", orderDetails.Address1);
                    command.Parameters.AddWithValue("@Country", orderDetails.Country);
                    command.Parameters.AddWithValue("@State", orderDetails.State);
                    command.Parameters.AddWithValue("@City", orderDetails.City);
                    command.Parameters.AddWithValue("@PostalCode", orderDetails.PostalCode);
                    if(orderDetails.Phone != "") { command.Parameters.AddWithValue("@Phone", orderDetails.Phone); }
                    else { command.Parameters.AddWithValue("@Phone", orderDetails.mobileNo); }
                    
                    command.Parameters.AddWithValue("@OrderId", orderDetails.OrderId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<OrderDetails> GetOrderDetails(string orderId)
        {
            List<OrderDetails> orders = new List<OrderDetails>();

            try
            {
                using (SqlConnection _con = new SqlConnection(GetConnectionstring()))
                {
                    using (SqlCommand _cmd = _con.CreateCommand())
                    {
                        _cmd.CommandType = CommandType.StoredProcedure;
                        _cmd.CommandText = "[Get_orderdetails]";
                        _cmd.Parameters.AddWithValue("@Orderid", string.IsNullOrEmpty(orderId) ? (object)DBNull.Value : orderId);

                        _con.Open();

                        using (SqlDataReader dr = _cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                OrderDetails order = new OrderDetails
                                {
                                    Id = dr["Id"] != DBNull.Value && int.TryParse(dr["Id"].ToString(), out int id) ? id : 0, // ✅ Safe conversion
                                    Name = dr["Name"] != DBNull.Value ? dr["Name"].ToString() : string.Empty,
                                    City = dr["City"] != DBNull.Value ? dr["City"].ToString() : string.Empty,
                                    State = dr["State"] != DBNull.Value ? dr["State"].ToString() : string.Empty,
                                    Address = dr["Address"] != DBNull.Value ? dr["Address"].ToString() : string.Empty,
                                    Country = dr["Country"] != DBNull.Value ? dr["Country"].ToString() : string.Empty,
                                    PostalCode = dr["PostalCode"] != DBNull.Value ? dr["PostalCode"].ToString() : string.Empty,
                                    Phone = dr["Phone"] != DBNull.Value ? dr["Phone"].ToString() : string.Empty,
                                    TotalAmount = dr["TotalAmount"] != DBNull.Value && decimal.TryParse(dr["TotalAmount"].ToString(), out decimal amount) ? amount : 0m, // ✅ Safe conversion
                                    OrderDate = dr["OrderDate"] != DBNull.Value ? Convert.ToDateTime(dr["OrderDate"]) : DateTime.MinValue,
                                    OrderId = dr["Orderid"] != DBNull.Value ? dr["Orderid"].ToString() : string.Empty
                                };
                                orders.Add(order);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching order details", ex);
            }

            return orders;
        }

    }
}

