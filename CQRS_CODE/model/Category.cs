namespace CQRS_CODE;

public class Category
{

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation property: One Category can have many Products
    public List<Product> Products { get; set; } = new();
}