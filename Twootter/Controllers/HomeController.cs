using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Twootter.Data;

namespace Twootter.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const int FeedSize = 30;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var posts = await _db.Posts
                .Include(p => p.Owner)
                .OrderByDescending(p => p.CreatedAtUtc)
                .Take(FeedSize)
                .ToListAsync();
            return View(posts);
        }
    }
}
