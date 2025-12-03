using LMS.Models;

namespace LMS.PLL.ViewModels;

public class StudentDashboardViewModel
{
    public List<Enrollment> Enrollments { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
    public string StudentName { get; set; } = string.Empty;
    public double OverallProgress { get; set; }
    public List<TeacherInfo> Teachers { get; set; } = new();
}

public class TeacherInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? ProfilePicturePath { get; set; }
}