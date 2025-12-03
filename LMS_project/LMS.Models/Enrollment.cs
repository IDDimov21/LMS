namespace LMS.Models;

public class Enrollment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime JoinDate { get; set; } = DateTime.UtcNow;
    public double? Grade { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsApproved { get; set; } = false;
}