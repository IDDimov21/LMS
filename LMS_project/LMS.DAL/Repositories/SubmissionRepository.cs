using LMS.Models;

namespace LMS.DAL.Repositories;

public class SubmissionRepository : JsonRepository<Submission>, ISubmissionRepository
{
    public SubmissionRepository() : base("submissions.json") { }

    protected override int GetId(Submission entity) => entity.Id;
    protected override void SetId(Submission entity, int id) => entity.Id = id;

    public async Task<IEnumerable<Submission>> GetByAssignmentIdAsync(int assignmentId)
    {
        var submissions = await GetAllAsync();
        return submissions.Where(s => s.AssignmentId == assignmentId);
    }

    public async Task<IEnumerable<Submission>> GetByStudentIdAsync(int studentId)
    {
        var submissions = await GetAllAsync();
        return submissions.Where(s => s.StudentId == studentId);
    }

    public async Task<Submission?> GetByAssignmentAndStudentAsync(int assignmentId, int studentId)
    {
        var submissions = await GetAllAsync();
        return submissions.FirstOrDefault(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
    }
}

public interface ISubmissionRepository : IRepository<Submission>
{
    Task<IEnumerable<Submission>> GetByAssignmentIdAsync(int assignmentId);
    Task<IEnumerable<Submission>> GetByStudentIdAsync(int studentId);
    Task<Submission?> GetByAssignmentAndStudentAsync(int assignmentId, int studentId);
}