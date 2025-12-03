using LMS.Models;

namespace LMS.DAL.Repositories;

public class MaterialRepository : JsonRepository<Material>, IMaterialRepository
{
    public MaterialRepository() : base("materials.json") { }

    protected override int GetId(Material entity) => entity.Id;
    protected override void SetId(Material entity, int id) => entity.Id = id;

    public async Task<IEnumerable<Material>> GetByCourseIdAsync(int courseId)
    {
        var materials = await GetAllAsync();
        return materials.Where(m => m.CourseId == courseId).OrderByDescending(m => m.UploadedAt);
    }
}

public interface IMaterialRepository : IRepository<Material>
{
    Task<IEnumerable<Material>> GetByCourseIdAsync(int courseId);
}