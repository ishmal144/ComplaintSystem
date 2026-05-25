using ComplaintManagementAPI.Models;
using Microsoft.Data.Sqlite;

namespace ComplaintManagementAPI.DataAccessLayer
{
    public class DALComplaint
    {
        private static readonly string _connectionString="/";
        public static IEnumerable<Complaint> GetComplaintss()
        {
            List<Complaint> complaints = new List<Complaint>();
            using (SqliteConnection conn = new SqliteConnection(_connectionString))
            {
                string query = "SELECT Id, Title, Description, CreatedDate, UserId, CategoryId, StatusId FROM Complaints ORDER BY Id DESC";
                using (SqliteCommand cmd = new SqliteCommand(query, conn))
                {
                    conn.Open();
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Complaint complaint = new Complaint();

                            complaint.Id = Convert.ToInt32(reader["Id"]);
                            complaint.Title = reader["Title"].ToString();
                            complaint.Description = reader["Description"].ToString();
                            complaint.CreatedDate = reader["CreatedDate"].ToString();
                            complaint.UserId = reader["UserId"] != DBNull.Value ? Convert.ToInt32(reader["UserId"]) : 0;
                            complaint.CategoryId = reader["CategoryId"] != DBNull.Value ? Convert.ToInt32(reader["CategoryId"]) : 0;
                            complaint.StatusId = reader["StatusId"] != DBNull.Value ? Convert.ToInt32(reader["StatusId"]) : 1;

                            complaints.Add(complaint);
                        }
                    }
                }
            }
            return complaints;
        }
    }
}
