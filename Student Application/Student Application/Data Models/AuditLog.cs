using System.ComponentModel.DataAnnotations;

namespace Student_Application.Data_Models
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }
        public int UserId { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
    }
}

