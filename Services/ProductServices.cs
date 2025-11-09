using System.Collections.Generic;
using System.Linq;
using DTOs;
using DTOs.Enums;
using ServiceContracts;

namespace Services
{
    public class ProductService : IProductService
    {
        // سینگلتون گذاشتم چون ما دیتابیس نداریم و میخوایم داده ها حفظ بشن . اگه اسکوپ بود هر بار ریکوئست داده ها ریست میشدن

        private readonly List<ProductsDTO> _products;

        public ProductService()
        {
            _products = new List<ProductsDTO>
            {
                new ProductsDTO { Id = 1, Name = "Product A", Category = CategoriesEnum.Category1, Price = 100 },
                new ProductsDTO { Id = 2, Name = "Product B", Category = CategoriesEnum.Category2, Price = 150 },
                new ProductsDTO { Id = 3, Name = "Product C", Category = CategoriesEnum.Category2, Price = 120 },
                new ProductsDTO { Id = 4, Name = "Product D", Category = CategoriesEnum.Category3, Price = 200 },
                new ProductsDTO { Id = 5, Name = "Product E", Category = CategoriesEnum.Category1, Price = 80 }
            };
        }

       

        public IEnumerable<ProductsDTO> GetByCategory(CategoriesEnum category)
        => _products.Where(p => p.Category == category);

        //FirstOrDefault چون ممکنه هیچ محصولی نباشه که قیمتش از بقیه بیشتر باشه پس از این متد استفاده کردم . تا اطمینان پیدا کنم که ارور نمیده
        public ProductsDTO? GetMostExpensive()
        => _products.OrderByDescending(p => p.Price).FirstOrDefault();

        public decimal GetTotalPrice()
            => _products.Sum(p => p.Price);

        //برای گروه بندی از دیکشنری استفاده کردم که کلیدش دسته بندی و مقدارش لیست محصولاته
        public Dictionary<CategoriesEnum, List<ProductsDTO>> GetGroupedByCategory()
         => _products
             .GroupBy(p => p.Category)
             .ToDictionary(g => g.Key, g => g.ToList());

        public double GetAveragePrice()
        => (double)_products.Average(p => p.Price);


        public IEnumerable<ProductsDTO> GetCategory1Products()
        => GetByCategory(CategoriesEnum.Category1);

    }
}
