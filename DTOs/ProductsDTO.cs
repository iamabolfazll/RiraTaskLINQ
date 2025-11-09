using DTOs.Enums;

namespace DTOs
{
    public class ProductsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        // کتگوری از جنس اینام هستش که توی پوشه اینام ها تعریف شده
        public CategoriesEnum Category { get; set; }
        public decimal Price { get; set; }
    }
}
