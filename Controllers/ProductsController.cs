using Microsoft.AspNetCore.Mvc;
using MVC_TagHelpers_DZ.Models;

namespace MVC_TagHelpers_DZ.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Edit()
        {
            var product = new ProductModel();

            return View(product);
        }
        public IActionResult Details()
        {
            var product = new ProductModel();

            return View(product);
        }
    }
}
