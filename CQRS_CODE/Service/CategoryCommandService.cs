namespace CQRS_CODE;

public class CategoryCommandService : ICategoryCommand
{
    private readonly ICCategory _repository;

    public CategoryCommandService(ICCategory repository)
    {
        _repository = repository;
    }

    public async Task<CategoryDTO> AddCategoryAsync(CreateCategoryDTO dto)
    {
        var category = new Category { Name = dto.Name };
        var created = await _repository.AddCategoryAsync(category);

        return new CategoryDTO
        {
            Id = created.Id,
            Name = created.Name
        };
    }

    public async Task<CategoryDTO?> UpdateCategoryAsync(int id, CreateCategoryDTO dto)
    {
        var updated = await _repository.UpdateCategoryAsync(new Category
        {
            Id = id,
            Name = dto.Name
        });

        if (updated is null)
            return null;

        return new CategoryDTO
        {
            Id = updated.Id,
            Name = updated.Name
        };
    }

    public Task<bool> DeleteCategoryAsync(int id) =>
        _repository.DeleteCategoryAsync(id);
}
