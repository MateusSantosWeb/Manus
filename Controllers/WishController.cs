using Microsoft.AspNetCore.Mvc;
using WishListWeb.Services;

namespace WishListWeb.Controllers
{
    public class WishController : Controller
    {
        private readonly ApiServices _apiService;

        public WishController(ApiServices apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var wishes = await _apiService.GetWishes();
            return View(wishes);
        }
    }
}