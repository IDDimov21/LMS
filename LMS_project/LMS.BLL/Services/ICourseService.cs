using LMS.Models;

namespace LMS.BLL.Services;

public interface ICourseService
{
    Task<Course> CreateCourseAsync(string name, string subject, string description, int teacherId);
    Task<IEnumerable<Course>> GetCoursesByTeacherAsync(int teacherId);
    Task<Course?> GetCourseByIdAsync(int courseId);
    Task<Course?> GetCourseByCourseKeyAsync(string courseKey);
    Task<Course> UpdateCourseAsync(Course course);
    Task<bool> DeleteCourseAsync(int courseId);
    string GenerateCourseKey();
}