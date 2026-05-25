using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using ComplaintManagementAPI.Models;
using System;
using System.Collections.Generic;

namespace ComplaintManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly string _connectionString;

        public CategoriesController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. GET: api/Categories (Saari categories dekhna)
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            List<Category> categories = new List<Category>();
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "SELECT CategoryId, CategoryName FROM Categories";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    conn.Open();
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                CategoryName = reader["CategoryName"].ToString()
                            });
                        }
                    }
                }
            }
            return Ok(categories);
        }

        // 2. POST: api/Categories (Nayi category add karna)
        [HttpPost]
        public IActionResult CreateCategory([FromBody] Category newCategory)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "INSERT INTO Categories (CategoryName) VALUES (@name)";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newCategory.CategoryName);
                    conn.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqliteException)
                    {
                        return BadRequest(new { message = "Yeh Category pehle se maujood hai!" });
                    }
                }
            }
            return Ok(new { message = "Category successfully add ho gayi!" });
        }

        // 3. PUT: api/Categories/{id} (Poora Category object update karna)
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, [FromBody] Category updatedCategory)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Categories SET CategoryName = @name WHERE CategoryId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", updatedCategory.CategoryName);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Category nahi mili!" });
                }
            }
            return Ok(new { message = "Category successfully update ho gayi!" });
        }

        // 4. PATCH: api/Categories/{id} (Sirf Category ka naam partial update/patch karna)
        [HttpPatch("{id}")]
        public IActionResult PatchCategoryName(int id, [FromBody] string newCategoryName)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Categories SET CategoryName = @name WHERE CategoryId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", newCategoryName);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Category nahi mili!" });
                }
            }
            return Ok(new { message = "Category name partially patch ho gaya!" });
        }

        // 5. DELETE: api/Categories/{id} (Category delete karna)
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "DELETE FROM Categories WHERE CategoryId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Category nahi mili!" });
                }
            }
            return Ok(new { message = "Category successfully delete ho gayi!" });
        }
    }
}