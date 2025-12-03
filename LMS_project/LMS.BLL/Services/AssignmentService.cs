using LMS.DAL.Repositories;
using LMS.Models;

namespace LMS.BLL.Services;

public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository _assignmentRepository;

    public AssignmentService(IAssignmentRepository assignmentRepository)
    {
        _assignmentRepository = assignmentRepository;
    }

    public async Task<Assignment> CreateAssignmentAsync(int courseId, string title, string description, DateTime dueDate, int maxPoints, int teacherId)
    {
        var assignment = new Assignment
        {
            CourseId = courseId,
            Title = title,
            Description = description,
            DueDate = dueDate,
            MaxPoints = maxPoints,
            CreatedByTeacherId = teacherId
        };

        var createdAssignment = await _assignmentRepository.AddAsync(assignment);
        await _assignmentRepository.SaveAsync();

        return createdAssignment;
    }

    public async Task<IEnumerable<Assignment>> GetCourseAssignmentsAsync(int courseId)
    {
        return await _assignmentRepository.GetByCourseIdAsync(courseId);
    }

    public async Task<Assignment?> GetAssignmentByIdAsync(int assignmentId)
    {
        return await _assignmentRepository.GetByIdAsync(assignmentId);
    }

    public async Task<Assignment> UpdateAssignmentAsync(Assignment assignment)
    {
        var updatedAssignment = await _assignmentRepository.UpdateAsync(assignment);
        await _assignmentRepository.SaveAsync();
        return updatedAssignment;
    }

    public async Task<bool> DeleteAssignmentAsync(int assignmentId)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
        if (assignment != null)
        {
            assignment.IsActive = false;
            await _assignmentRepository.UpdateAsync(assignment);
            await _assignmentRepository.SaveAsync();
            return true;
        }
        return false;
    }
}