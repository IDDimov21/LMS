using LMS.Models;

namespace LMS.DAL.Repositories;

public class EnrollmentRepository : JsonRepository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository() : base("enrollments.json") { }

    protected override int GetId(Enrollment entity) => entity.Id;
    protected override void SetId(Enrollment entity, int id) => entity.Id = id;

    public async Task<IEnumerable<Enrollment>> GetByUserIdAsync(int userId)
    {
        var enrollments = await GetAllAsync();
        return enrollments.Where(e => e.UserId == userId && e.IsActive);
    }

    public async Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId)
    {
        var enrollments = await GetAllAsync();
        return enrollments.Where(e => e.CourseId == courseId && e.IsActive);
    }

    public async Task<Enrollment?> GetByUserAndCourseAsync(int userId, int courseId)
    {
        var enrollments = await GetAllAsync();
        return enrollments.FirstOrDefault(e => e.UserId == userId && e.CourseId == courseId);
    }
}

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<IEnumerable<Enrollment>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId);
    Task<Enrollment?> GetByUserAndCourseAsync(int userId, int courseId);
}