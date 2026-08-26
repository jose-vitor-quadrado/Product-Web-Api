public class Product
{
    public int Id { get; set; }
    public string Description { get; set; }
    public string Color { get; set; }
    public string Brand { get; set; }
    public bool IsActive { get; set; }

    public Product(
        int id, 
        string description, 
        string color, 
        string brand, 
        bool isActive
    )
    {
        Id = id;
        Description = description;
        Color = color;
        Brand = brand;
        IsActive = isActive;
    }

    public Product() {}
}