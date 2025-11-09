using DTOs;
using DTOs.Enums;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;

namespace RiraTaskLINQ.ViewModels
{
    // از ویو مدل استفاده کردم چون چندین اکشن مختلف رو باید به یک ویو پاس بدم
    public class ProductActionsViewModel
    {
        public IEnumerable<ProductsDTO> Category1Products { get; set; }
        public ProductsDTO MostExpensiveProduct { get; set; }
        public decimal TotalPrice { get; set; }
        //وقتی از دیکشنری استفاده میکنیم که کلیدشون اینام باشه و مقدارشون لیست از محصولات باشه
        public Dictionary<CategoriesEnum, List<ProductsDTO>> GroupedProducts { get; set; }
        public decimal AveragePrice { get; set; }
    }
}