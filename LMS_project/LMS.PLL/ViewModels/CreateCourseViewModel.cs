using System.ComponentModel.DataAnnotations;

namespace LMS.PLL.ViewModels;

public class CreateCourseViewModel
{
    [Required]
    [Display(Name = "Course Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}