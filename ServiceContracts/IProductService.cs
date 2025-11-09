using DTOs;
using DTOs.Enums;

namespace ServiceContracts
{
    public interface IProductService
    {
        IEnumerable<ProductsDTO> GetByCategory(CategoriesEnum category);
        ProductsDTO? GetMostExpensive();
        decimal GetTotalPrice();
        Dictionary<CategoriesEnum, List<ProductsDTO>> GetGroupedByCategory();
        double GetAveragePrice();
        IEnumerable<ProductsDTO> GetCategory1Products();
    }


}
