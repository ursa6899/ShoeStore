using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;
using System.Text.Json;

namespace ShoeStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var cart = HttpContext.Session.GetString("Cart") ?? "{}";
            var cartDict = JsonSerializer.Deserialize<Dictionary<int, int>>(cart) ?? new Dictionary<int, int>();

            if (cartDict.ContainsKey(id)) cartDict[id] += quantity;
            else cartDict[id] = quantity;

            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cartDict));
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.Session.GetString("Cart") ?? "{}";
            var cartDict = JsonSerializer.Deserialize<Dictionary<int, int>>(cart) ?? new Dictionary<int, int>();

            var shoeIds = cartDict.Keys.ToList();
            var shoes = await _context.Shoes.Where(s => shoeIds.Contains(s.Id)).ToListAsync();

            var viewModel = shoes.Select(s => new
            {
                Shoe = s,
                Quantity = cartDict[s.Id],
                Total = (s.HasDiscount ? s.DiscountedPrice : s.Price) * cartDict[s.Id]
            }).ToList();

            ViewBag.TotalSum = viewModel.Sum(x => x.Total);
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var cart = HttpContext.Session.GetString("Cart") ?? "{}";
            var cartDict = JsonSerializer.Deserialize<Dictionary<int, int>>(cart) ?? new Dictionary<int, int>();

            if (!cartDict.Any()) return RedirectToAction("Index");

            var order = new Order { UserId = userId, Date = DateTime.Now, Status = "Новый" };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var kvp in cartDict)
            {
                var shoe = await _context.Shoes.FindAsync(kvp.Key);
                if (shoe != null && shoe.Stock >= kvp.Value)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ShoeId = shoe.Id,
                        Quantity = kvp.Value,
                        PriceAtMoment = shoe.HasDiscount ? shoe.DiscountedPrice : shoe.Price
                    });
                    shoe.Stock -= kvp.Value; // Пересчет остатков
                }
            }

            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index", "Home");
        }
    }
}