using LMS.DAL.Repositories;
using LMS.Models;

namespace LMS.BLL.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<Course> CreateCourseAsync(string name, string subject, string description, int teacherId)
    {
        var course = new Course
        {
            Name = name,
            Subject = subject,
            Description = description,
            CreatedByTeacherId = teacherId,
            CourseKey = GenerateCourseKey()
        };

        var createdCourse = await _courseRepository.AddAsync(course);
        await _courseRepository.SaveAsync();

        return createdCourse;
    }

    public async Task<IEnumerable<Course>> GetCoursesByTeacherAsync(int teacherId)
    {
        return await _courseRepository.GetByTeacherIdAsync(teacherId);
    }

    public async Task<Course?> GetCourseByIdAsync(int courseId)
    {
        return await _courseRepository.GetByIdAsync(courseId);
    }

    public async Task<Course?> GetCourseByCourseKeyAsync(string courseKey)
    {
        return await _courseRepository.GetByCourseKeyAsync(courseKey);
    }

    public async Task<Course> UpdateCourseAsync(Course course)
    {
        var updatedCourse = await _courseRepository.UpdateAsync(course);
        await _courseRepository.SaveAsync();
        return updatedCourse;
    }

    public async Task<bool> DeleteCourseAsync(int courseId)
    {
        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course != null)
        {
            course.IsActive = false;
            await _courseRepository.UpdateAsync(course);
            await _courseRepository.SaveAsync();
            return true;
        }
        return false;
    }

    public string GenerateCourseKey()
    {
        string courseKey;
        do
        {
            courseKey = Guid.NewGuid().ToString("N")[..8].ToUpper();
        } while (GetCourseByCourseKeyAsync(courseKey).Result != null);
        
        return courseKey;
    }
}