namespace MySimpleApi; // Это говорит: "Этот файл принадлежит проекту MySimpleApi"

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}