using LMS.Models;

namespace LMS.PLL.ViewModels;

public class TeacherDashboardViewModel
{
    public List<Course> Courses { get; set; } = new();
    public string TeacherName { get; set; } = string.Empty;
    public int TotalStudents { get; set; }
    public double AverageGradingPercentage { get; set; }
    public List<RecentActivityViewModel> RecentActivities { get; set; } = new();
}

public class RecentActivityViewModel
{
    public string StudentName { get; set; } = string.Empty;
    public string Activity { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public DateTime Timestamp { get; set; }
    public string ActivityType { get; set; } = string.Empty; // "submission", "enrollment", "completion"
    public string? StudentProfilePicturePath { get; set; }
}