using Microsoft.EntityFrameworkCore;

namespace CQRS_CODE;

public class Rep_QueryCategory : IQCategory
{
    private readonly AppDbContext _context;

    public Rep_QueryCategory(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync();
    }

    public async Task<CategoryDTO?> GetCategoryByIdAsync(int id)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name
            })
            .FirstOrDefaultAsync();
    }
}
