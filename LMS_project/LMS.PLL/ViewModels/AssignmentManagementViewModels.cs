using LMS.Models;
using System.ComponentModel.DataAnnotations;

namespace LMS.PLL.ViewModels;

public class ViewSubmissionsViewModel
{
    public Assignment Assignment { get; set; } = null!;
    public List<Submission> Submissions { get; set; } = new();
}

public class EditAssignmentViewModel
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Due date is required")]
    [DataType(DataType.DateTime)]
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);

    [Required(ErrorMessage = "Maximum points is required")]
    [Range(1, 1000, ErrorMessage = "Maximum points must be between 1 and 1000")]
    public int MaxPoints { get; set; } = 100;
}

