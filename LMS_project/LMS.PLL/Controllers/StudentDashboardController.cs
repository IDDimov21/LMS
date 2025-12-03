using Microsoft.AspNetCore.Mvc;
using LMS.BLL.Services;
using LMS.PLL.ViewModels;
using LMS.PLL.Filters;
using LMS.DAL.Repositories;

namespace LMS.PLL.Controllers;

[AuthorizeRole("Student")]
public class StudentDashboardController : Controller
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly ICourseService _courseService;
    private readonly IMaterialService _materialService;
    private readonly IAssignmentService _assignmentService;
    private readonly ISubmissionService _submissionService;
    private readonly IUserRepository _userRepository;

    public StudentDashboardController(
        IEnrollmentService enrollmentService,
        ICourseService courseService,
        IMaterialService materialService,
        IAssignmentService assignmentService,
        ISubmissionService submissionService,
        IUserRepository userRepository)
    {
        _enrollmentService = enrollmentService;
        _courseService = courseService;
        _materialService = materialService;
        _assignmentService = assignmentService;
        _submissionService = submissionService;
        _userRepository = userRepository;
    }

    public async Task<IActionResult> Index()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var studentId))
        {
            return RedirectToAction("Login", "Account");
        }

        var enrollments = await _enrollmentService.GetStudentEnrollmentsAsync(studentId);

        var courses = new List<LMS.Models.Course>();
        var teachers = new List<TeacherInfo>();
        var totalAssignments = 0;
        var completedAssignments = 0;

        foreach (var enrollment in enrollments)
        {
            var course = await _courseService.GetCourseByIdAsync(enrollment.CourseId);
            if (course != null)
            {
                courses.Add(course);
                
                // Get teacher info
                var teacher = await _userRepository.GetByIdAsync(course.CreatedByTeacherId);
                if (teacher != null && !teachers.Any(t => t.Id == teacher.Id))
                {
                    teachers.Add(new TeacherInfo
                    {
                        Id = teacher.Id,
                        Name = teacher.Name,
                        Email = teacher.Email,
                        Subject = course.Subject,
                        ProfilePicturePath = teacher.ProfilePicturePath
                    });
                }

                // Calculate progress
                var assignments = await _assignmentService.GetCourseAssignmentsAsync(course.Id);
                totalAssignments += assignments.Count();
                
                var submissions = await _submissionService.GetStudentSubmissionsAsync(studentId);
                var courseSubmissions = submissions.Where(s => assignments.Any(a => a.Id == s.AssignmentId));
                completedAssignments += courseSubmissions.Count();
            }
        }

        var overallProgress = totalAssignments > 0 ? Math.Round((double)completedAssignments / totalAssignments * 100, 1) : 0;

        var viewModel = new StudentDashboardViewModel
        {
            Enrollments = enrollments.ToList(),
            Courses = courses,
            StudentName = HttpContext.Session.GetString("UserName") ?? "",
            OverallProgress = overallProgress,
            Teachers = teachers
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult JoinCourse()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> JoinCourse(JoinCourseViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var studentId))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            await _enrollmentService.EnrollStudentAsync(studentId, model.CourseKey);
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> CourseDetails(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        if (course == null)
            return NotFound();

        var materials = await _materialService.GetCourseMaterialsAsync(id);
        var assignments = await _assignmentService.GetCourseAssignmentsAsync(id);

        var viewModel = new StudentCourseDetailsViewModel
        {
            Course = course,
            Materials = materials.ToList(),
            Assignments = assignments.ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> SubmitAssignment(int assignmentId)
    {
        var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
        if (assignment == null)
            return NotFound();

        var viewModel = new SubmitAssignmentViewModel
        {
            AssignmentId = assignment.Id,
            AssignmentTitle = assignment.Title,
            AssignmentDescription = assignment.Description,
            DueDate = assignment.DueDate,
            MaxPoints = assignment.MaxPoints
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> SubmitAssignment(SubmitAssignmentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var studentId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        string? filePath = null;
        if (model.File != null && model.File.Length > 0)
        {
            // Simple file handling - in a real application, you'd want proper file storage
            var fileName = $"{studentId}_{model.AssignmentId}_{DateTime.UtcNow:yyyyMMddHHmmss}_{model.File.FileName}";
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsPath);
            
            filePath = Path.Combine(uploadsPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }
            
            filePath = $"/uploads/{fileName}";
        }

        await _submissionService.SubmitAssignmentAsync(model.AssignmentId, studentId, model.Content, filePath);

        // Get the course ID to redirect back to course details
        var assignment = await _assignmentService.GetAssignmentByIdAsync(model.AssignmentId);
        return RedirectToAction("CourseDetails", new { id = assignment?.CourseId });
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var viewModel = new ProfileViewModel
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
            ProfilePicturePath = user.ProfilePicturePath,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Profile(ProfileUpdateViewModel model)
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var profileViewModel = new ProfileViewModel
            {
                Id = user!.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                ProfilePicturePath = user.ProfilePicturePath,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };
            return View(profileViewModel);
        }

        var existingUser = await _userRepository.GetByIdAsync(userId);
        if (existingUser != null)
        {
            existingUser.Name = model.Name;
            existingUser.Email = model.Email;
            
            // Handle profile picture upload
            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                var fileName = $"{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}_{model.ProfilePicture.FileName}";
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                Directory.CreateDirectory(uploadsPath);
                
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(stream);
                }
                
                // Store the relative path
                existingUser.ProfilePicturePath = $"/uploads/profiles/{fileName}";
            }

            await _userRepository.UpdateAsync(existingUser);
            await _userRepository.SaveAsync();

            // Update session
            HttpContext.Session.SetString("UserName", existingUser.Name);
            HttpContext.Session.SetString("UserProfilePicture", existingUser.ProfilePicturePath ?? "");
        }

        return RedirectToAction("Profile");
    }
}