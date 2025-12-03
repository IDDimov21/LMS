using LMS.Models;

namespace LMS.BLL.Services;

public interface IAssignmentService
{
    Task<Assignment> CreateAssignmentAsync(int courseId, string title, string description, DateTime dueDate, int maxPoints, int teacherId);
    Task<IEnumerable<Assignment>> GetCourseAssignmentsAsync(int courseId);
    Task<Assignment?> GetAssignmentByIdAsync(int assignmentId);
    Task<Assignment> UpdateAssignmentAsync(Assignment assignment);
    Task<bool> DeleteAssignmentAsync(int assignmentId);
}