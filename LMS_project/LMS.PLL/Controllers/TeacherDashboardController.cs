using Microsoft.AspNetCore.Mvc;
using LMS.BLL.Services;
using LMS.DAL.Repositories;
using LMS.PLL.ViewModels;
using LMS.PLL.Filters;

namespace LMS.PLL.Controllers;

[AuthorizeRole("Teacher")]
public class TeacherDashboardController : Controller
{
    private readonly ICourseService _courseService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly IMaterialService _materialService;
    private readonly IAssignmentService _assignmentService;
    private readonly ISubmissionService _submissionService;
    private readonly IUserRepository _userRepository;

    public TeacherDashboardController(
        ICourseService courseService,
        IEnrollmentService enrollmentService,
        IMaterialService materialService,
        IAssignmentService assignmentService,
        ISubmissionService submissionService,
        IUserRepository userRepository)
    {
        _courseService = courseService;
        _enrollmentService = enrollmentService;
        _materialService = materialService;
        _assignmentService = assignmentService;
        _submissionService = submissionService;
        _userRepository = userRepository;
    }

    public async Task<IActionResult> Index()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var teacherId))
        {
            return RedirectToAction("Login", "Account");
        }

        var courses = await _courseService.GetCoursesByTeacherAsync(teacherId);
        
        // Calculate real statistics
        var totalStudents = 0;
        var totalGradedSubmissions = 0;
        var totalPossiblePoints = 0;
        var recentActivities = new List<RecentActivityViewModel>();

        foreach (var course in courses)
        {
            var enrollments = await _enrollmentService.GetCourseEnrollmentsAsync(course.Id);
            totalStudents += enrollments.Count();

            var assignments = await _assignmentService.GetCourseAssignmentsAsync(course.Id);
            foreach (var assignment in assignments)
            {
                var submissions = await _submissionService.GetAssignmentSubmissionsAsync(assignment.Id);
                foreach (var submission in submissions)
                {
                    if (submission.Points.HasValue)
                    {
                        totalGradedSubmissions++;
                        totalPossiblePoints += assignment.MaxPoints;
                    }
                }
            }

            // Get recent activities for this course
            foreach (var enrollment in enrollments.Take(3)) // Limit to 3 recent per course
            {
                var submissions = await _submissionService.GetStudentSubmissionsAsync(enrollment.UserId);
                var recentSubmission = submissions.OrderByDescending(s => s.SubmittedAt).FirstOrDefault();
                if (recentSubmission != null)
                {
                    var student = await _userRepository.GetByIdAsync(enrollment.UserId);
                    var studentName = student?.Name ?? $"Student #{enrollment.UserId}";
                    
                    recentActivities.Add(new RecentActivityViewModel
                    {
                        StudentName = studentName,
                        Activity = "submitted assignment",
                        CourseName = course.Name,
                        CourseId = course.Id,
                        Timestamp = recentSubmission.SubmittedAt,
                        ActivityType = "submission",
                        StudentProfilePicturePath = student?.ProfilePicturePath
                    });
                }
            }
        }

        var averageGradingPercentage = totalPossiblePoints > 0 ? 
            Math.Round((double)totalGradedSubmissions / totalPossiblePoints * 100, 1) : 0;

        var viewModel = new TeacherDashboardViewModel
        {
            Courses = courses.ToList(),
            TeacherName = HttpContext.Session.GetString("UserName") ?? "",
            TotalStudents = totalStudents,
            AverageGradingPercentage = averageGradingPercentage,
            RecentActivities = recentActivities.OrderByDescending(a => a.Timestamp).Take(5).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult CreateCourse()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(CreateCourseViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var teacherId))
        {
            return RedirectToAction("Login", "Account");
        }

        await _courseService.CreateCourseAsync(model.Name, model.Subject, model.Description, teacherId);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> CourseDetails(int id)
    {
        var course = await _courseService.GetCourseByIdAsync(id);
        if (course == null)
            return NotFound();

        var enrollments = await _enrollmentService.GetCourseEnrollmentsAsync(id);
        var materials = await _materialService.GetCourseMaterialsAsync(id);
        var assignments = await _assignmentService.GetCourseAssignmentsAsync(id);

        // Get student names and calculate real statistics
        var enrollmentsWithStudents = new List<EnrollmentWithStudent>();
        var totalSubmissions = 0;
        var gradedSubmissions = 0;
        var totalGradePoints = 0.0;
        var totalPossiblePoints = 0;

        foreach (var enrollment in enrollments)
        {
            // Get real student name
            var student = await _userRepository.GetByIdAsync(enrollment.UserId);
            var studentName = student?.Name ?? $"Student #{enrollment.UserId}";
            var studentEmail = student?.Email ?? $"student{enrollment.UserId}@example.com";
            
            enrollmentsWithStudents.Add(new EnrollmentWithStudent
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                CourseId = enrollment.CourseId,
                JoinDate = enrollment.JoinDate,
                Grade = enrollment.Grade,
                IsActive = enrollment.IsActive,
                IsApproved = enrollment.IsApproved,
                StudentName = studentName,
                StudentEmail = studentEmail,
                StudentProfilePicturePath = student?.ProfilePicturePath
            });

            // Calculate student's average grade from submissions
            var studentSubmissions = await _submissionService.GetStudentSubmissionsAsync(enrollment.UserId);
            var courseSubmissions = studentSubmissions.Where(s => assignments.Any(a => a.Id == s.AssignmentId));
            
            if (courseSubmissions.Any())
            {
                var gradedCourseSubmissions = courseSubmissions.Where(s => s.Points.HasValue).ToList();
                if (gradedCourseSubmissions.Any())
                {
                    var studentTotalPoints = gradedCourseSubmissions.Sum(s => s.Points!.Value);
                    var studentMaxPoints = gradedCourseSubmissions.Sum(s => 
                        assignments.First(a => a.Id == s.AssignmentId).MaxPoints);
                    
                    if (studentMaxPoints > 0)
                    {
                        var studentGrade = (studentTotalPoints / studentMaxPoints) * 100;
                        totalGradePoints += studentGrade;
                        gradedSubmissions++;
                    }
                }
            }
        }

        // Calculate assignment completion rate
        foreach (var assignment in assignments)
        {
            var submissions = await _submissionService.GetAssignmentSubmissionsAsync(assignment.Id);
            totalSubmissions += submissions.Count();
            totalPossiblePoints += assignment.MaxPoints;
        }

        var assignmentCompletionRate = enrollmentsWithStudents.Count > 0 && assignments.Any() ? 
            Math.Round((double)totalSubmissions / (enrollmentsWithStudents.Count * assignments.Count()) * 100, 1) : 0;

        var averageGrade = gradedSubmissions > 0 ? Math.Round(totalGradePoints / gradedSubmissions, 1) : 0;

        var statistics = new CourseStatisticsViewModel
        {
            AverageGrade = averageGrade,
            AssignmentCompletionRate = assignmentCompletionRate,
            TotalSubmissions = totalSubmissions,
            GradedSubmissions = gradedSubmissions
        };

        var viewModel = new CourseDetailsViewModel
        {
            Course = course,
            Enrollments = enrollmentsWithStudents,
            Materials = materials.ToList(),
            Assignments = assignments.ToList(),
            Statistics = statistics
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult CreateAssignment(int courseId)
    {
        var viewModel = new CreateAssignmentViewModel
        {
            CourseId = courseId,
            DueDate = DateTime.UtcNow.AddDays(7)
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAssignment(CreateAssignmentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var teacherId))
        {
            return RedirectToAction("Login", "Account");
        }

        await _assignmentService.CreateAssignmentAsync(
            model.CourseId, 
            model.Title, 
            model.Description, 
            model.DueDate, 
            model.MaxPoints, 
            teacherId);

        return RedirectToAction("CourseDetails", new { id = model.CourseId });
    }

    [HttpGet]
    public async Task<IActionResult> ViewSubmissions(int assignmentId)
    {
        var assignment = await _assignmentService.GetAssignmentByIdAsync(assignmentId);
        if (assignment == null)
            return NotFound();

        var submissions = await _submissionService.GetAssignmentSubmissionsAsync(assignmentId);
        
        var viewModel = new ViewSubmissionsViewModel
        {
            Assignment = assignment,
            Submissions = submissions.ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> EditAssignment(int id)
    {
        var assignment = await _assignmentService.GetAssignmentByIdAsync(id);
        if (assignment == null)
            return NotFound();

        var viewModel = new EditAssignmentViewModel
        {
            Id = assignment.Id,
            CourseId = assignment.CourseId,
            Title = assignment.Title,
            Description = assignment.Description,
            DueDate = assignment.DueDate,
            MaxPoints = assignment.MaxPoints
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> EditAssignment(EditAssignmentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var assignment = await _assignmentService.GetAssignmentByIdAsync(model.Id);
        if (assignment == null)
            return NotFound();

        assignment.Title = model.Title;
        assignment.Description = model.Description;
        assignment.DueDate = model.DueDate;
        assignment.MaxPoints = model.MaxPoints;

        await _assignmentService.UpdateAssignmentAsync(assignment);

        return RedirectToAction("CourseDetails", new { id = model.CourseId });
    }

    [HttpPost]
    public async Task<IActionResult> GradeSubmission(int submissionId, int points, string? feedback)
    {
        await _submissionService.GradeSubmissionAsync(submissionId, points, feedback);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveStudent(int enrollmentId, int courseId)
    {
        await _enrollmentService.UnenrollStudentAsync(enrollmentId);
        return RedirectToAction("CourseDetails", new { id = courseId });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStudentGrade(int enrollmentId, int courseId, double grade)
    {
        var enrollments = await _enrollmentService.GetCourseEnrollmentsAsync(courseId);
        var enrollment = enrollments.FirstOrDefault(e => e.Id == enrollmentId);
        if (enrollment != null)
        {
            enrollment.Grade = grade;
            await _enrollmentService.UpdateEnrollmentAsync(enrollment);
        }
        return Json(new { success = true });
    }

    [HttpGet]
    public IActionResult UploadMaterial(int courseId)
    {
        var viewModel = new UploadMaterialViewModel
        {
            CourseId = courseId
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> UploadMaterial(UploadMaterialViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userIdString = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out var teacherId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        string? filePath = null;
        if (model.File != null && model.File.Length > 0)
        {
            var fileName = $"{teacherId}_{model.CourseId}_{DateTime.UtcNow:yyyyMMddHHmmss}_{model.File.FileName}";
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsPath);
            
            filePath = Path.Combine(uploadsPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.File.CopyToAsync(stream);
            }
            
            filePath = $"/uploads/{fileName}";
        }

        await _materialService.CreateMaterialAsync(model.CourseId, model.Title, filePath ?? "", model.Description, teacherId);

        return RedirectToAction("CourseDetails", new { id = model.CourseId });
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