using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using ComplaintManagementAPI.Models;
using System;
using System.Collections.Generic;

namespace ComplaintManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        private readonly string _connectionString;

        public StatusController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // 1. GET: api/Status (Saare Statuses dekhna)
        [HttpGet]
        public ActionResult<IEnumerable<Status>> GetStatuses()
        {
            List<Status> statuses = new List<Status>();
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "SELECT StatusId, StatusName FROM Status";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    conn.Open();
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            statuses.Add(new Status
                            {
                                StatusId = Convert.ToInt32(reader["StatusId"]),
                                StatusName = reader["StatusName"].ToString()
                            });
                        }
                    }
                }
            }
            return Ok(statuses);
        }

        // 2. POST: api/Status (Naya Status add karna)
        [HttpPost]
        public IActionResult CreateStatus([FromBody] Status newStatus)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "INSERT INTO Status (StatusName) VALUES (@name)";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newStatus.StatusName);
                    conn.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqliteException)
                    {
                        return BadRequest(new { message = "Yeh Status pehle se maujood hai!" });
                    }
                }
            }
            return Ok(new { message = "Naya Status successfully add ho gaya!" });
        }

        // 3. PUT: api/Status/{id} (Poora Status object update karna)
        [HttpPut("{id}")]
        public IActionResult UpdateStatusName(int id, [FromBody] Status updatedStatus)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Status SET StatusName = @name WHERE StatusId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", updatedStatus.StatusName);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Status nahi mila!" });
                }
            }
            return Ok(new { message = "Status successfully update ho gaya!" });
        }

        // 4. PATCH: api/Status/{id} (Sirf Status ka naam partial update karna)
        [HttpPatch("{id}")]
        public IActionResult PatchStatusName(int id, [FromBody] string newStatusName)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "UPDATE Status SET StatusName = @name WHERE StatusId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", newStatusName);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Status nahi mila!" });
                }
            }
            return Ok(new { message = "Status name partially patch ho gaya!" });
        }

        // 5. DELETE: api/Status/{id} (Status delete karna)
        [HttpDelete("{id}")]
        public IActionResult DeleteStatus(int id)
        {
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "DELETE FROM Status WHERE StatusId = @id";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0) return NotFound(new { message = "Status nahi mila!" });
                }
            }
            return Ok(new { message = "Status successfully delete ho gaya!" });
        }
    }
}