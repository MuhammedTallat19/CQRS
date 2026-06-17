namespace CQRS_CODE;

public interface ICategoryQuery
{
    Task<List<CategoryDTO>> GetAllCategoriesAsync();
    Task<CategoryDTO?> GetCategoryByIdAsync(int id);
}
