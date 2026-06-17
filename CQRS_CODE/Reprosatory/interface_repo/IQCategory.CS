namespace CQRS_CODE;

public interface IQCategory
{
    Task<List<CategoryDTO>> GetAllCategoriesAsync();
    Task<CategoryDTO?> GetCategoryByIdAsync(int id);
}
