using LMS.DAL.Repositories;
using LMS.Models;

namespace LMS.BLL.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly ICourseRepository _courseRepository;

    public EnrollmentService(IEnrollmentRepository enrollmentRepository, ICourseRepository courseRepository)
    {
        _enrollmentRepository = enrollmentRepository;
        _courseRepository = courseRepository;
    }

    public async Task<Enrollment> EnrollStudentAsync(int studentId, string courseKey)
    {
        var course = await _courseRepository.GetByCourseKeyAsync(courseKey);
        if (course == null)
            throw new InvalidOperationException("Invalid course key.");

        var existingEnrollment = await _enrollmentRepository.GetByUserAndCourseAsync(studentId, course.Id);
        if (existingEnrollment != null)
            throw new InvalidOperationException("Student is already enrolled in this course.");

        var enrollment = new Enrollment
        {
            UserId = studentId,
            CourseId = course.Id,
            IsApproved = true // Auto-approve for simplicity
        };

        var createdEnrollment = await _enrollmentRepository.AddAsync(enrollment);
        await _enrollmentRepository.SaveAsync();

        return createdEnrollment;
    }

    public async Task<IEnumerable<Enrollment>> GetStudentEnrollmentsAsync(int studentId)
    {
        return await _enrollmentRepository.GetByUserIdAsync(studentId);
    }

    public async Task<IEnumerable<Enrollment>> GetCourseEnrollmentsAsync(int courseId)
    {
        return await _enrollmentRepository.GetByCourseIdAsync(courseId);
    }

    public async Task<bool> ApproveEnrollmentAsync(int enrollmentId)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId);
        if (enrollment != null)
        {
            enrollment.IsApproved = true;
            await _enrollmentRepository.UpdateAsync(enrollment);
            await _enrollmentRepository.SaveAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> UnenrollStudentAsync(int enrollmentId)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(enrollmentId);
        if (enrollment != null)
        {
            enrollment.IsActive = false;
            await _enrollmentRepository.UpdateAsync(enrollment);
            await _enrollmentRepository.SaveAsync();
            return true;
        }
        return false;
    }

    public async Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment)
    {
        var updatedEnrollment = await _enrollmentRepository.UpdateAsync(enrollment);
        await _enrollmentRepository.SaveAsync();
        return updatedEnrollment;
    }
}