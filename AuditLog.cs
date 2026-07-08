using System;

namespace SmartLearnApp.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Action { get; set; } = "";
        public string Category { get; set; } = "";
        public string Username { get; set; } = "";
        public int? UserId { get; set; }
        public string Details { get; set; } = "";
        public string IpAddress { get; set; } = "";
    }
}