namespace Application.DTOs;

public class CategoryWithProducts
{
    public int Id {get; set;}
    public string Name {get; set;}=null!;
    public bool IsActive {get; set;}

    public List<ProductDto> Products {get; set;}=[];
}
