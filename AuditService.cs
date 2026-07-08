using SmartLearnApp.Data;
using SmartLearnApp.Models;
using SmartLearnApp.Logging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace SmartLearnApp.Services
{
    public class AuditService
    {
        private readonly SmartLearnDbContext _context;

        public AuditService(SmartLearnDbContext context)
        {
            _context = context;
        }

        public void LogAction(string action, string category, string username, int? userId, string details, string ipAddress = "Localhost")
        {
            try
            {
                var audit = new AuditLog
                {
                    Action = action,
                    Category = category,
                    Username = username,
                    UserId = userId,
                    Details = details,
                    IpAddress = ipAddress,
                    Timestamp = DateTime.Now
                };

                _context.AuditLogs.Add(audit);
                _context.SaveChanges();

                Logger.Info("Audit", $"Audit action recorded: {action}", username);
            }
            catch (Exception ex)
            {
                Logger.Error("Audit", "Failed to save audit log.", ex, username);

                Console.WriteLine("\n========== AUDIT ERROR ==========");
                Console.WriteLine($"Message         : {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception : {ex.InnerException.Message}");
                }

                Console.WriteLine($"Exception Type  : {ex.GetType().Name}");
                Console.WriteLine("=================================\n");
            }
        }

            public List<AuditLog> GetUserActivity(int userId)
        {
            return _context.AuditLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp)
                .ToList();
        }


        public List<AuditLog> GetRecentActivity()
        {
            return _context.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Take(20)
                .ToList();
        }
    }
}
