namespace CQRS_CODE;

public class CategoryQueryService : ICategoryQuery
{
    private readonly IQCategory _repository;

    public CategoryQueryService(IQCategory repository)
    {
        _repository = repository;
    }

    public Task<List<CategoryDTO>> GetAllCategoriesAsync() =>
        _repository.GetAllCategoriesAsync();

    public Task<CategoryDTO?> GetCategoryByIdAsync(int id) =>
        _repository.GetCategoryByIdAsync(id);
}
