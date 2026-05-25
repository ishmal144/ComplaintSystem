using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using ComplaintManagementAPI.Models;
using System;
using System.Collections.Generic;
using ComplaintManagementAPI.DataAccessLayer;

namespace ComplaintManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintsController : ControllerBase
    {
        private readonly string _connectionString;

        public ComplaintsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. GET: api/Complaints
        

        [HttpGet]
        public ActionResult<IEnumerable<Complaint>> GetComplaints()
        {
       
         
            return Ok(DALComplaint.GetComplaintss());
        }

        // 2. POST: api/Complaints
        [HttpPost]
        public IActionResult CreateComplaint([FromBody] Complaint newComplaint)
        {
            string dateNow = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "INSERT INTO Complaints (Title, Description, CreatedDate, UserId, CategoryId, StatusId) VALUES (@title, @description, @date, @userId, @categoryId, 1)";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", newComplaint.Title);
                    cmd.Parameters.AddWithValue("@description", newComplaint.Description);
                    cmd.Parameters.AddWithValue("@date", dateNow);
                    cmd.Parameters.AddWithValue("@userId", newComplaint.UserId);
                    cmd.Parameters.AddWithValue("@categoryId", newComplaint.CategoryId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Complaint save ho gayi!" });
        }

        // 3. PUT: api/Complaints/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateComplaint(int id, [FromBody] Complaint updatedComplaint)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Complaints SET Title = @title, Description = @description, CategoryId = @catId, StatusId = @statusId WHERE Id = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@title", updatedComplaint.Title);
                    cmd.Parameters.AddWithValue("@description", updatedComplaint.Description);
                    cmd.Parameters.AddWithValue("@catId", updatedComplaint.CategoryId);
                    cmd.Parameters.AddWithValue("@statusId", updatedComplaint.StatusId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Complaint complete update ho gayi!" });
        }

        // 4. PATCH: api/Complaints/{id}/status
        [HttpPatch("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] int newStatusId)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Complaints SET StatusId = @statusId WHERE Id = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@statusId", newStatusId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Status update ho gaya!" });
        }

        // 5. DELETE: api/Complaints/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteComplaint(int id)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "DELETE FROM Complaints WHERE Id = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Complaint delete ho gayi!" });
        }
    }
}