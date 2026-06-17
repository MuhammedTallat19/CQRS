namespace CQRS_CODE;

public interface IProduct
{
    Task<List<Product>> GetAllProductsAsync();
}