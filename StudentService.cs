using SmartLearnApp.Data;
using SmartLearnApp.Models;
using SmartLearnApp.Logging;
using SmartLearnApp.Validators;
using SmartLearnApp.Exceptions;
using Microsoft.EntityFrameworkCore;
using week21;

namespace SmartLearnApp.Services
{
    public class StudentService
    {
        private readonly SmartLearnDbContext _context;

        public StudentService(SmartLearnDbContext context)
        {
            _context = context;
        }

        public string RegisterStudent(string username, string email, string password)
        {
            try
            {
                Logger.Info("Student", "Registration attempt.", username);

                if (!InputValidator.IsValidUsername(username, out string usernameError))
                    return usernameError;

                if (!InputValidator.IsValidEmail(email, out string emailError))
                    return emailError;

                if (!InputValidator.IsValidPassword(password, out string passwordError))
                    return passwordError;

                if (_context.Users.Any(u => u.Username == username))
                    throw new DuplicateUsernameException(username);

                if (_context.Users.Any(u => u.Email == email))
                    throw new DuplicateEmailException(email);

                var user = new User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = password,
                    Role = "Student"
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return "Registration successful.";
            }
            catch (Exception ex)
            {
                Logger.Error("Student", "Registration error.", ex, username);
                return ex.Message;
            }
        }

        public async Task<object?> GetStudentDashboard(int studentId)
        {
            return null;
        }
    }
}