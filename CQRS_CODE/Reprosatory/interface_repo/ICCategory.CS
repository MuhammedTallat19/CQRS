namespace CQRS_CODE;

public interface ICCategory
{
    Task<Category> AddCategoryAsync(Category category);
    Task<Category?> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(int id);
}
