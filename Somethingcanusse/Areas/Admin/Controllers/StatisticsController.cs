using ComputerSales.Domain.Entity.E_Order;
using ComputerSales.Infrastructure.Persistence;
using ComputerSalesProject_MVC.Areas.Admin.Models.StatictistViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "admin")]
    [Area("Admin")]
    [Route("Admin/[controller]/[action]")]
    public class StatisticsController : Controller
    {
        private readonly AppDbContext _db;

        public StatisticsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var vm = new StatisticFilterVM
            {
                Type = "month",
                Year = DateTime.Now.Year,
                Month = DateTime.Now.Month
            };

            ViewData["Title"] = "Thống kê doanh thu";
            return View("StatictistHome", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(StatisticFilterVM vm)
        {
            vm.Type = string.IsNullOrWhiteSpace(vm.Type) ? "month" : vm.Type.Trim().ToLowerInvariant();
            vm.Year ??= DateTime.Now.Year;
            vm.Month ??= DateTime.Now.Month;

            var query = _db.Orders
                .AsNoTracking()
                .Where(o => o.Status && o.OrderStatus == OrderStatus.DaGiaoThanhCong);

            var result = new List<StatisticResultVM>();

            if (vm.Type == "day" && vm.FromDate.HasValue && vm.ToDate.HasValue)
            {
                var start = vm.FromDate.Value.Date;
                var end = vm.ToDate.Value.Date;
                if (start > end)
                {
                    (start, end) = (end, start);
                }

                var data = await query
                    .Where(o => o.OrderTime >= start && o.OrderTime < end.AddDays(1))
                    .GroupBy(o => o.OrderTime.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalRevenue = g.Sum(x => x.GrandTotal),
                        OrderCount = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                result = data
                    .Select(r => new StatisticResultVM
                    {
                        Label = r.Date.ToString("dd/MM/yyyy"),
                        TotalRevenue = r.TotalRevenue,
                        OrderCount = r.OrderCount
                    })
                    .ToList();

                vm.FromDate = start;
                vm.ToDate = end;
            }
            else if (vm.Type == "month")
            {
                var year = vm.Year!.Value;
                var month = vm.Month!.Value;

                var data = await query
                    .Where(o => o.OrderTime.Year == year && o.OrderTime.Month == month)
                    .GroupBy(o => o.OrderTime.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalRevenue = g.Sum(x => x.GrandTotal),
                        OrderCount = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                result = data
                    .Select(r => new StatisticResultVM
                    {
                        Label = r.Date.ToString("dd/MM/yyyy"),
                        TotalRevenue = r.TotalRevenue,
                        OrderCount = r.OrderCount
                    })
                    .ToList();
            }
            else if (vm.Type == "year")
            {
                var year = vm.Year!.Value;

                var data = await query
                    .Where(o => o.OrderTime.Year == year)
                    .GroupBy(o => o.OrderTime.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        TotalRevenue = g.Sum(x => x.GrandTotal),
                        OrderCount = g.Count()
                    })
                    .OrderBy(x => x.Month)
                    .ToListAsync();

                result = data
                    .Select(r => new StatisticResultVM
                    {
                        Label = $"Tháng {r.Month}",
                        TotalRevenue = r.TotalRevenue,
                        OrderCount = r.OrderCount
                    })
                    .ToList();
            }
            else if (vm.Type == "week")
            {
                var referenceDate = vm.FromDate?.Date ?? DateTime.Now.Date;
                var diff = (7 + (referenceDate.DayOfWeek - DayOfWeek.Monday)) % 7;
                var startOfWeek = referenceDate.AddDays(-diff);
                var endOfWeek = startOfWeek.AddDays(6);

                var data = await query
                    .Where(o => o.OrderTime >= startOfWeek && o.OrderTime < endOfWeek.AddDays(1))
                    .GroupBy(o => o.OrderTime.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        TotalRevenue = g.Sum(x => x.GrandTotal),
                        OrderCount = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToListAsync();

                result = data
                    .Select(r => new StatisticResultVM
                    {
                        Label = r.Date.ToString("dd/MM/yyyy"),
                        TotalRevenue = r.TotalRevenue,
                        OrderCount = r.OrderCount
                    })
                    .ToList();

                vm.FromDate = startOfWeek;
                vm.ToDate = endOfWeek;
            }
            else
            {
                TempData["InfoMessage"] = "Loại thống kê không hợp lệ.";
            }

            if (result.Count == 0 && !TempData.ContainsKey("InfoMessage"))
            {
                TempData["InfoMessage"] = "Không có đơn hàng nào trong khoảng thời gian đã chọn.";
            }

            vm.Results = result;
            ViewData["Title"] = "Thống kê doanh thu";
            return View("StatictistHome", vm);
        }

        [HttpGet]
        public IActionResult StatictistHome()
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> StatictistHome(StatisticFilterVM vm)
        {
            return Index(vm);
        }
    }
}
