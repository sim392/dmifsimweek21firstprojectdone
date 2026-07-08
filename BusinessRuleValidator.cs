using SmartLearnApp.Data;
using Microsoft.EntityFrameworkCore;

namespace SmartLearnApp.Validators
{
    public class BusinessRuleValidator
    {
        private readonly SmartLearnDbContext _context;

        public BusinessRuleValidator(SmartLearnDbContext context)
        {
            _context = context;
        }

        public bool CanEnroll(int studentId, int courseId, out string reason)
        {
            reason = "";

            var student = _context.Users.FirstOrDefault(u => u.UserId == studentId);
            if (student == null)
            {
                reason = "Student does not exist.";
                return false;
            }

            var course = _context.Courses.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                reason = "Course does not exist.";
                return false;
            }

            bool alreadyEnrolled = _context.Enrollments
                .Any(e => e.StudentId == studentId && e.CourseId == courseId);

            if (alreadyEnrolled)
            {
                reason = "Student is already enrolled in this course.";
                return false;
            }

            if (course.CurrentEnrollmentCount >= course.MaxCapacity)
            {
                reason = "Course is full.";
                return false;
            }

            int activeCount = _context.Enrollments
                .Count(e => e.StudentId == studentId);

            if (activeCount >= 5)
            {
                reason = "Student cannot enroll in more than 5 active courses.";
                return false;
            }

            return true;
        }

        public bool CanDropCourse(int enrollmentId, out string reason)
        {
            reason = "";

            var enrollment = _context.Enrollments.FirstOrDefault(e => e.EnrollmentId == enrollmentId);

            if (enrollment == null)
            {
                reason = "Enrollment does not exist.";
                return false;
            }

            if ((DateTime.Now - enrollment.EnrollmentDate).TotalDays > 90)
            {
                reason = "Drop deadline has passed.";
                return false;
            }

            return true;
        }

        public bool CanMarkAsCompleted(int progress, out string reason)
        {
            reason = "";

            if (progress != 100)
            {
                reason = "Course can only be marked completed when progress is 100%.";
                return false;
            }

            return true;
        }

        public bool CanCreateCourse(int instructorId, string title, out string reason)
        {
            reason = "";

            bool instructorExists = _context.Instructors.Any(i => i.InstructorId == instructorId);
            if (!instructorExists)
            {
                reason = "Instructor does not exist.";
                return false;
            }

            bool titleExists = _context.Courses.Any(c => c.Title == title);
            if (titleExists)
            {
                reason = "Course title already exists.";
                return false;
            }

            int courseCount = _context.Courses.Count(c => c.InstructorId == instructorId);
            if (courseCount >= 10)
            {
                reason = "Instructor cannot create more than 10 courses.";
                return false;
            }

            return true;
        }

        public bool CanUpdateProgress(int enrollmentId, int newProgress, out string reason)
        {
            reason = "";

            if (newProgress < 0 || newProgress > 100)
            {
                reason = "Progress must be between 0 and 100.";
                return false;
            }

            var enrollment = _context.Enrollments.FirstOrDefault(e => e.EnrollmentId == enrollmentId);

            if (enrollment == null)
            {
                reason = "Enrollment does not exist.";
                return false;
            }

            if (newProgress < enrollment.ProgressPercentage)
            {
                reason = "Progress cannot decrease.";
                return false;
            }

            return true;
        }
    }
}

