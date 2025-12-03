using LMS.Models;

namespace LMS.PLL.ViewModels;

public class CourseDetailsViewModel
{
    public Course Course { get; set; } = null!;
    public List<EnrollmentWithStudent> Enrollments { get; set; } = new();
    public List<Material> Materials { get; set; } = new();
    public List<Assignment> Assignments { get; set; } = new();
    public CourseStatisticsViewModel Statistics { get; set; } = new();
}

public class EnrollmentWithStudent
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime JoinDate { get; set; }
    public double? Grade { get; set; }
    public bool IsActive { get; set; }
    public bool IsApproved { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public string? StudentProfilePicturePath { get; set; }
}

public class CourseStatisticsViewModel
{
    public double AverageGrade { get; set; }
    public double AssignmentCompletionRate { get; set; }
    public int TotalSubmissions { get; set; }
    public int GradedSubmissions { get; set; }
}

public class StudentCourseDetailsViewModel
{
    public Course Course { get; set; } = null!;
    public List<Material> Materials { get; set; } = new();
    public List<Assignment> Assignments { get; set; } = new();
}