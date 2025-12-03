using LMS.Models;

namespace LMS.DAL.Repositories;

public class AssignmentRepository : JsonRepository<Assignment>, IAssignmentRepository
{
    public AssignmentRepository() : base("assignments.json") { }

    protected override int GetId(Assignment entity) => entity.Id;
    protected override void SetId(Assignment entity, int id) => entity.Id = id;

    public async Task<IEnumerable<Assignment>> GetByCourseIdAsync(int courseId)
    {
        var assignments = await GetAllAsync();
        return assignments.Where(a => a.CourseId == courseId && a.IsActive).OrderBy(a => a.DueDate);
    }

    public async Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId)
    {
        var assignments = await GetAllAsync();
        return assignments.Where(a => a.CreatedByTeacherId == teacherId && a.IsActive);
    }
}

public interface IAssignmentRepository : IRepository<Assignment>
{
    Task<IEnumerable<Assignment>> GetByCourseIdAsync(int courseId);
    Task<IEnumerable<Assignment>> GetByTeacherIdAsync(int teacherId);
}