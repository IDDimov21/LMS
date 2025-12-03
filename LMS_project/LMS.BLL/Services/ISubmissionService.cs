using LMS.Models;

namespace LMS.BLL.Services;

public interface ISubmissionService
{
    Task<Submission> SubmitAssignmentAsync(int assignmentId, int studentId, string content, string? filePath = null);
    Task<IEnumerable<Submission>> GetAssignmentSubmissionsAsync(int assignmentId);
    Task<IEnumerable<Submission>> GetStudentSubmissionsAsync(int studentId);
    Task<Submission?> GetSubmissionAsync(int assignmentId, int studentId);
    Task<Submission> GradeSubmissionAsync(int submissionId, int points, string? feedback);
}