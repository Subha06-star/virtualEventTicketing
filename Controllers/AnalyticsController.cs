using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using VirtualEventTicketingSystem.Data;    // for ApplicationDbContext
using VirtualEventTicketingSystem.Models;  // for Event, Category, Purchase

namespace VirtualEventTicketingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetRevenueData()
        {
            var revenueByMonth = await _context.Purchases
                .GroupBy(p => new { p.PurchaseDate.Year, p.PurchaseDate.Month })
                .Select(g => new
                {
                    month = $"{g.Key.Year}-{g.Key.Month:00}",
                    revenue = g.Sum(p => p.TotalAmount)
                })
                .OrderBy(x => x.month)
                .ToListAsync();

            return Json(revenueByMonth);
        }

        [HttpGet]
        public async Task<IActionResult> GetEventSalesData()
        {
            var eventSales = await _context.Purchases
                .Include(p => p.Event)
                .GroupBy(p => p.Event.Title)
                .Select(g => new
                {
                    eventName = g.Key,
                    ticketsSold = g.Sum(p => p.Quantity),
                    revenue = g.Sum(p => p.TotalAmount)
                })
                .OrderByDescending(x => x.ticketsSold)
                .Take(10)
                .ToListAsync();

            return Json(eventSales);
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            var totalRevenue = await _context.Purchases.SumAsync(p => p.TotalAmount);
            var totalTicketsSold = await _context.Purchases.SumAsync(p => p.Quantity);
            var totalEvents = await _context.Events.CountAsync();
            var totalCustomers = await _context.Users.CountAsync();

            var stats = new
            {
                totalRevenue,
                totalTicketsSold,
                totalEvents,
                totalCustomers
            };

            return Json(stats);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategorySales()
        {
            var categorySales = await _context.Purchases
                .Include(p => p.Event)
                .GroupBy(p => p.Event.Category)   // <-- Fixed here: just use the string
                .Select(g => new
                {
                    category = g.Key,
                    sales = g.Sum(p => p.Quantity)
                })
                .ToListAsync();

            return Json(categorySales);
        }
    }
}
