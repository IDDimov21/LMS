using System.ComponentModel.DataAnnotations;

namespace LMS.PLL.ViewModels;

public class JoinCourseViewModel
{
    [Required]
    [Display(Name = "Course Key")]
    public string CourseKey { get; set; } = string.Empty;
}