using Microsoft.AspNetCore.Mvc;
using ShoeStore.Data;
using Microsoft.EntityFrameworkCore;

namespace ShoeStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Landing()
        {
            return View();
        }

        
        public async Task<IActionResult> Index()
        {
            var shoes = await _context.Shoes.Include(s => s.Category).ToListAsync();

            // Логика скидки: проверяем заказы за ПРОШЛЫЙ месяц
            var today = DateTime.Now;
            var firstDayOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            var lastDayOfLastMonth = firstDayOfLastMonth.AddMonths(1).AddDays(-1);

            foreach (var shoe in shoes)
            {
                // Если заказов НЕ БЫЛО, ставим флаг скидки
                bool hadOrders = await _context.OrderItems
                    .Include(oi => oi.Order)
                    .AnyAsync(oi => oi.ShoeId == shoe.Id &&
                                    oi.Order.Date >= firstDayOfLastMonth &&
                                    oi.Order.Date <= lastDayOfLastMonth);

                shoe.HasDiscount = !hadOrders;
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(shoes);
        }

        
        public async Task<IActionResult> Details(int id)
        {
            var shoe = await _context.Shoes
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shoe == null) return NotFound();

            // Проверяем скидку (тот же алгоритм)
            var today = DateTime.Now;
            var firstDayOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            var lastDayOfLastMonth = firstDayOfLastMonth.AddMonths(1).AddDays(-1);

            bool hadOrders = await _context.OrderItems
                .Include(oi => oi.Order)
                .AnyAsync(oi => oi.ShoeId == shoe.Id &&
                                oi.Order.Date >= firstDayOfLastMonth &&
                                oi.Order.Date <= lastDayOfLastMonth);
            shoe.HasDiscount = !hadOrders;

            return View(shoe);
        }
    }
}