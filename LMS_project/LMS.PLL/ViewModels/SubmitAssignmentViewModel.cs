using System.ComponentModel.DataAnnotations;

namespace LMS.PLL.ViewModels;

public class SubmitAssignmentViewModel
{
    public int AssignmentId { get; set; }
    public string AssignmentTitle { get; set; } = string.Empty;
    public string AssignmentDescription { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public int MaxPoints { get; set; }
    
    [Required(ErrorMessage = "Submission content is required")]
    [StringLength(2000, ErrorMessage = "Submission content cannot exceed 2000 characters")]
    public string Content { get; set; } = string.Empty;
    
    public IFormFile? File { get; set; }
}

