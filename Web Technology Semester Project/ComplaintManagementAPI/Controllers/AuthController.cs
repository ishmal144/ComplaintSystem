using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using ComplaintManagementAPI.Models;
using System;
using System.Collections.Generic;

namespace ComplaintManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _connectionString;

        public AuthController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. GET: api/Auth (Saare Users aur Admins dekhna)
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            List<User> users = new List<User>();
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "SELECT UserId, Name, Email, Password, Role FROM Users";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    conn.Open();
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Name = reader["Name"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                Role = reader["Role"].ToString()
                            });
                        }
                    }
                }
            }
            return Ok(users);
        }

        // 2. POST: api/Auth/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "INSERT INTO Users (Name, Email, Password, Role) VALUES (@name, @email, @password, @role)";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newUser.Name);
                    cmd.Parameters.AddWithValue("@email", newUser.Email);
                    cmd.Parameters.AddWithValue("@password", newUser.Password);
                    cmd.Parameters.AddWithValue("@role", string.IsNullOrEmpty(newUser.Role) ? "User" : newUser.Role);

                    conn.Open();
                    try { cmd.ExecuteNonQuery(); }
                    catch (SqliteException) { return BadRequest(new { message = "Email pehle se register hai!" }); }
                }
            }
            return Ok(new { message = "User successfully register ho gaya!" });
        }

        // 3. POST: api/Auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginData)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "SELECT UserId, Name, Email, Role FROM Users WHERE Email = @email AND Password = @password";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loginData.Email);
                    cmd.Parameters.AddWithValue("@password", loginData.Password);
                    conn.Open();
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return Ok(new
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Name = reader["Name"].ToString(),
                                Email = reader["Email"].ToString(),
                                Role = reader["Role"].ToString(),
                                message = "Login Kamyab!"
                            });
                        }
                    }
                }
            }
            return Unauthorized(new { message = "Ghalat Email ya Password!" });
        }

        // 4. PUT: api/Auth/{id} (Poora User Profile Update karna)
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Users SET Name = @name, Email = @email, Password = @password, Role = @role WHERE UserId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", updatedUser.Name);
                    cmd.Parameters.AddWithValue("@email", updatedUser.Email);
                    cmd.Parameters.AddWithValue("@password", updatedUser.Password);
                    cmd.Parameters.AddWithValue("@role", updatedUser.Role);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "User nahi mila!" });
                }
            }
            return Ok(new { message = "User profile fully update ho gayi!" });
        }

        // 5. PATCH: api/Auth/{id}/role (Sirf User ka Role partial update karna - e.g., User se Admin banana)
        [HttpPatch("{id}/role")]
        public IActionResult PatchUserRole(int id, [FromBody] string newRole)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Users SET Role = @role WHERE UserId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@role", newRole);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "User not found!" });
                }
            }
            return Ok(new { message = "User role partially patched!" });
        }

        // 6. DELETE: api/Auth/{id} (Account delete karna)
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "DELETE FROM Users WHERE UserId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "User not found!" });
                }
            }
            return Ok(new { message = "User account permanently deleted!" });
        }
    }
}