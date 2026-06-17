namespace CQRS_CODE;

public interface ICategoryCommand
{
    Task<CategoryDTO> AddCategoryAsync(CreateCategoryDTO dto);
    Task<CategoryDTO?> UpdateCategoryAsync(int id, CreateCategoryDTO dto);
    Task<bool> DeleteCategoryAsync(int id);
}
