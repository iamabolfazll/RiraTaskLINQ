using System.Diagnostics;
using DTOs;
using DTOs.Enums;
using Microsoft.AspNetCore.Mvc;
using RiraTaskLINQ.ViewModels;
using ServiceContracts;

namespace RiraTaskLINQ.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }
        // Route("/") برای اینکه این اکشن به عنوان صفحه اصلی باشه 
        [Route("/")]
        public IActionResult Summary()
        {

            var model = new ProductActionsViewModel
            {
                Category1Products = _service.GetCategory1Products(),
                MostExpensiveProduct = _service.GetMostExpensive(),
                TotalPrice = _service.GetTotalPrice(),
                GroupedProducts = _service.GetGroupedByCategory(),
                AveragePrice = (decimal)_service.GetAveragePrice()
            };

            return View(model);
        }
    }


}
