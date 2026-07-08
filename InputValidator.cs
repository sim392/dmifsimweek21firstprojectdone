using System.Text.RegularExpressions;

namespace SmartLearnApp.Validators
{
    public static class InputValidator
    {
        // Validate Email
        public static bool IsValidEmail(string email, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(email))
            {
                error = "Email cannot be empty.";
                return false;
            }

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(email, pattern))
            {
                error = "Invalid email format.";
                return false;
            }

            return true;
        }

        // Validate Username
        public static bool IsValidUsername(string username, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                error = "Username cannot be empty.";
                return false;
            }

            if (username.Length < 3 || username.Length > 20)
            {
                error = "Username must be between 3 and 20 characters.";
                return false;
            }

            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_-]+$"))
            {
                error = "Username can only contain letters, numbers, underscores (_), and hyphens (-).";
                return false;
            }

            return true;
        }

        // Validate Password
        public static bool IsValidPassword(string password, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(password))
            {
                error = "Password cannot be empty.";
                return false;
            }

            if (password.Length < 8)
            {
                error = "Password must be at least 8 characters long.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                error = "Password must contain at least one uppercase letter.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                error = "Password must contain at least one lowercase letter.";
                return false;
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                error = "Password must contain at least one digit.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[\W_]"))
            {
                error = "Password must contain at least one special character.";
                return false;
            }

            return true;
        }

        // Validate Course Progress
        public static bool IsValidProgress(int progress, out string error)
        {
            error = "";

            if (progress < 0 || progress > 100)
            {
                error = "Progress must be between 0 and 100.";
                return false;
            }

            return true;
        }

        // Validate Course Title
        public static bool IsValidCourseTitle(string title, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(title))
            {
                error = "Course title cannot be empty.";
                return false;
            }

            if (title.Length < 5 || title.Length > 100)
            {
                error = "Course title must be between 5 and 100 characters.";
                return false;
            }

            return true;
        }
    }
}