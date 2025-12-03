using LMS.Models;

namespace LMS.BLL.Services;

public interface IMaterialService
{
    Task<Material> CreateMaterialAsync(int courseId, string title, string filePath, string? description, int uploadedByUserId);
    Task<IEnumerable<Material>> GetCourseMaterialsAsync(int courseId);
    Task<Material?> GetMaterialByIdAsync(int materialId);
    Task<bool> DeleteMaterialAsync(int materialId);
}