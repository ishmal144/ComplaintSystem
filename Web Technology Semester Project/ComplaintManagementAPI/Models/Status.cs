namespace ComplaintManagementAPI.Models
{
    public class Status
    {
        public int StatusId { get; set; }
        public string? StatusName { get; set; } // 'Pending', 'In Progress', 'Resolved'
    }
}