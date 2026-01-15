using ComputerSales.Domain.Entity.ECategory;
using ComputerSales.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ComputerSalesProject_MVC.Areas.Admin.Pages.Accessories
{
    [Authorize(Roles = "admin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public List<AccessoriesItem> Items { get; set; } = new();
        public string? Query { get; set; }

        public class AccessoriesItem
        {
            public long AccessoriesID { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        public async Task OnGetAsync(string? q = null, CancellationToken ct = default)
        {
            Query = q;
            var query = _db.accessories.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(a => a.Name.Contains(q));
            }

            Items = await query
                .OrderBy(a => a.Name)
                .Select(a => new AccessoriesItem
                {
                    AccessoriesID = a.AccessoriesID,
                    Name = a.Name
                })
                .ToListAsync(ct);
        }
    }
}

