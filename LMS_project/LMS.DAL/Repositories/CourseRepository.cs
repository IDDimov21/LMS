using LMS.Models;

namespace LMS.DAL.Repositories;

public class CourseRepository : JsonRepository<Course>, ICourseRepository
{
    public CourseRepository() : base("courses.json") { }

    protected override int GetId(Course entity) => entity.Id;
    protected override void SetId(Course entity, int id) => entity.Id = id;

    public async Task<Course?> GetByCourseKeyAsync(string courseKey)
    {
        var courses = await GetAllAsync();
        return courses.FirstOrDefault(c => c.CourseKey.Equals(courseKey, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Course>> GetByTeacherIdAsync(int teacherId)
    {
        var courses = await GetAllAsync();
        return courses.Where(c => c.CreatedByTeacherId == teacherId && c.IsActive);
    }
}

public interface ICourseRepository : IRepository<Course>
{
    Task<Course?> GetByCourseKeyAsync(string courseKey);
    Task<IEnumerable<Course>> GetByTeacherIdAsync(int teacherId);
}