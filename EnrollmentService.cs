using SmartLearnApp.Data;
using SmartLearnApp.Exceptions;
using SmartLearnApp.Logging;
using SmartLearnApp.Validators;
using Microsoft.EntityFrameworkCore;

namespace SmartLearnApp.Services
{
    public class EnrollmentService
    {
        private readonly SmartLearnDbContext _context;
        private readonly BusinessRuleValidator _businessValidator;
        private readonly AuditService _auditService;

        public EnrollmentService(SmartLearnDbContext context)
        {
            _context = context;
            _businessValidator = new BusinessRuleValidator(context);
            _auditService = new AuditService(context);
        }

        public string EnrollStudent(int studentId, int courseId, string username)
        {
            try
            {
                Logger.Info("Enrollment", $"Enrollment attempt for CourseId {courseId}", username);

                if (!_businessValidator.CanEnroll(studentId, courseId, out string reason))
                    return reason;

                var course = _context.Courses.FirstOrDefault(c => c.CourseId == courseId);

                if (course == null)
                    throw new CourseNotFoundException(courseId);

                var enrollment = new Models.Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.Now,
                    ProgressPercentage = 0,
                    Status = "Active"
                };

                _context.Enrollments.Add(enrollment);
                course.CurrentEnrollmentCount++;

                _context.SaveChanges();

                _auditService.LogAction(
                    "Student Enrollment",
                    "Enrollment",
                    username,
                    studentId,
                    $"{{\"CourseId\": {courseId}}}"
                );

                return "Enrollment successful.";
            }
            catch (CourseNotFoundException ex)
            {
                Logger.Error("Enrollment", ex.Message, ex, username);
                return ex.Message;
            }
            catch (DbUpdateException ex)
            {
                Logger.Error("Database", "Database error during enrollment.", ex, username);
                return "Database error occurred while enrolling.";
            }
            catch (Exception ex)
            {
                Logger.Error("Enrollment", "Unexpected error during enrollment.", ex, username);
                return "Unexpected error occurred.";
            }
        }

        public string UpdateProgress(int enrollmentId, int progress, string username)
        {
            try
            {
                if (!InputValidator.IsValidProgress(progress, out string inputError))
                    return inputError;

                if (!_businessValidator.CanUpdateProgress(enrollmentId, progress, out string reason))
                    return reason;

                var enrollment = _context.Enrollments.FirstOrDefault(e => e.EnrollmentId == enrollmentId);

                if (enrollment == null)
                    return "Enrollment not found.";

                enrollment.ProgressPercentage = progress;

                if (progress == 100)
                {
                    enrollment.Status = "Completed";
                    enrollment.CompletionDate = DateTime.Now;
                }

                _context.SaveChanges();

                _auditService.LogAction(
                    "Progress Update",
                    "Enrollment",
                    username,
                    enrollment.StudentId,
                    $"{{\"EnrollmentId\": {enrollmentId}, \"Progress\": {progress}}}"
                );

                return "Progress updated successfully.";
            }
            catch (Exception ex)
            {
                Logger.Error("Progress", "Error updating progress.", ex, username);
                return "Error updating progress.";
            }
        }
    }
}