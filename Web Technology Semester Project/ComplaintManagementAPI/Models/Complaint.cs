namespace ComplaintManagementAPI.Models
{
    public class Complaint
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? CreatedDate { get; set; }
        public int UserId { get; set; }      // Foreign Key
        public int CategoryId { get; set; }  // Foreign Key
        public int StatusId { get; set; }    // Foreign Key (Naya added)
    }
}