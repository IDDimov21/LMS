using LMS.DAL.Repositories;
using LMS.Models;

namespace LMS.BLL.Services;

public class SubmissionService : ISubmissionService
{
    private readonly ISubmissionRepository _submissionRepository;

    public SubmissionService(ISubmissionRepository submissionRepository)
    {
        _submissionRepository = submissionRepository;
    }

    public async Task<Submission> SubmitAssignmentAsync(int assignmentId, int studentId, string content, string? filePath = null)
    {
        var existingSubmission = await _submissionRepository.GetByAssignmentAndStudentAsync(assignmentId, studentId);
        if (existingSubmission != null)
        {
            existingSubmission.Content = content;
            existingSubmission.FilePath = filePath;
            existingSubmission.SubmittedAt = DateTime.UtcNow;
            
            var updatedSubmission = await _submissionRepository.UpdateAsync(existingSubmission);
            await _submissionRepository.SaveAsync();
            return updatedSubmission;
        }

        var submission = new Submission
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            Content = content,
            FilePath = filePath
        };

        var createdSubmission = await _submissionRepository.AddAsync(submission);
        await _submissionRepository.SaveAsync();

        return createdSubmission;
    }

    public async Task<IEnumerable<Submission>> GetAssignmentSubmissionsAsync(int assignmentId)
    {
        return await _submissionRepository.GetByAssignmentIdAsync(assignmentId);
    }

    public async Task<IEnumerable<Submission>> GetStudentSubmissionsAsync(int studentId)
    {
        return await _submissionRepository.GetByStudentIdAsync(studentId);
    }

    public async Task<Submission?> GetSubmissionAsync(int assignmentId, int studentId)
    {
        return await _submissionRepository.GetByAssignmentAndStudentAsync(assignmentId, studentId);
    }

    public async Task<Submission> GradeSubmissionAsync(int submissionId, int points, string? feedback)
    {
        var submission = await _submissionRepository.GetByIdAsync(submissionId);
        if (submission == null)
            throw new InvalidOperationException("Submission not found.");

        submission.Points = points;
        submission.Feedback = feedback;

        var gradedSubmission = await _submissionRepository.UpdateAsync(submission);
        await _submissionRepository.SaveAsync();

        return gradedSubmission;
    }
}