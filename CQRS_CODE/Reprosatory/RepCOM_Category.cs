using Microsoft.EntityFrameworkCore;

namespace CQRS_CODE;

public class RepCOM_Category : ICCategory
{
    private readonly AppDbContext _context;

    public RepCOM_Category(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Category> AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<Category?> UpdateCategoryAsync(Category category)
    {
        var existing = await _context.Categories.FindAsync(category.Id);
        if (existing is null)
            return null;

        existing.Name = category.Name;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var existing = await _context.Categories.FindAsync(id);
        if (existing is null)
            return false;

        _context.Categories.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
