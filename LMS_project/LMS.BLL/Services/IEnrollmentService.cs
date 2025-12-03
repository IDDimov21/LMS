using LMS.Models;

namespace LMS.BLL.Services;

public interface IEnrollmentService
{
    Task<Enrollment> EnrollStudentAsync(int studentId, string courseKey);
    Task<IEnumerable<Enrollment>> GetStudentEnrollmentsAsync(int studentId);
    Task<IEnumerable<Enrollment>> GetCourseEnrollmentsAsync(int courseId);
    Task<bool> ApproveEnrollmentAsync(int enrollmentId);
    Task<bool> UnenrollStudentAsync(int enrollmentId);
    Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment);
}