using LMS.DAL.Repositories;
using LMS.Models;

namespace LMS.BLL.Services;

public class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _materialRepository;

    public MaterialService(IMaterialRepository materialRepository)
    {
        _materialRepository = materialRepository;
    }

    public async Task<Material> CreateMaterialAsync(int courseId, string title, string filePath, string? description, int uploadedByUserId)
    {
        var material = new Material
        {
            CourseId = courseId,
            Title = title,
            FilePath = filePath,
            Description = description,
            UploadedByUserId = uploadedByUserId
        };

        var createdMaterial = await _materialRepository.AddAsync(material);
        await _materialRepository.SaveAsync();

        return createdMaterial;
    }

    public async Task<IEnumerable<Material>> GetCourseMaterialsAsync(int courseId)
    {
        return await _materialRepository.GetByCourseIdAsync(courseId);
    }

    public async Task<Material?> GetMaterialByIdAsync(int materialId)
    {
        return await _materialRepository.GetByIdAsync(materialId);
    }

    public async Task<bool> DeleteMaterialAsync(int materialId)
    {
        var result = await _materialRepository.DeleteAsync(materialId);
        if (result)
        {
            await _materialRepository.SaveAsync();
        }
        return result;
    }
}