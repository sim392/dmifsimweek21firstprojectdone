using System;

namespace SmartLearnApp.Exceptions
{
    public class DuplicateUsernameException : Exception
    {
        public DuplicateUsernameException(string username)
            : base($"Username '{username}' already exists.") { }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base($"Email '{email}' already exists.") { }
    }

    public class CourseNotFoundException : Exception
    {
        public CourseNotFoundException(int courseId)
            : base($"Course with ID {courseId} was not found.") { }
    }

    public class InvalidProgressUpdateException : Exception
    {
        public InvalidProgressUpdateException(string message)
            : base(message) { }
    }
}
