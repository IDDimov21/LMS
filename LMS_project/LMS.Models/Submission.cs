namespace LMS.Models;

public class Submission
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public int? Points { get; set; }
    public string? Feedback { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? FilePath { get; set; }
}