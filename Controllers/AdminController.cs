using Microsoft.AspNetCore.Mvc;
using ShoeStore.Data;
using Microsoft.EntityFrameworkCore;

namespace ShoeStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Проверка: только Admin может заходить
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            var shoes = await _context.Shoes.Include(s => s.Category).ToListAsync();
            return View(shoes);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int id, int stock)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            var shoe = await _context.Shoes.FindAsync(id);
            if (shoe != null)
            {
                shoe.Stock = stock;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Остаток '{shoe.Name}' изменён на {stock}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePrice(int id, decimal price)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");
            var shoe = await _context.Shoes.FindAsync(id);
            if (shoe != null)
            {
                shoe.Price = price;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Цена '{shoe.Name}' изменена на {price}";
            }
            return RedirectToAction("Index");
        }
    }
}