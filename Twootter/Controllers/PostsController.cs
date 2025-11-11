using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Twootter.Data;
using Twootter.Models;

namespace Twootter.Controllers
{
    [Authorize]
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly TimeSpan _editWindow = TimeSpan.FromMinutes(5);

        public PostsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Content")] Post input)
        {
            if (!ModelState.IsValid) return View(input);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var post = new Post
            {
                Content = input.Content.Trim(),
                OwnerId = user.Id,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.Posts.Add(post);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (user == null || post.OwnerId != user.Id) return Forbid();
            if (DateTime.UtcNow - post.CreatedAtUtc > _editWindow) return RedirectToAction("Index", "Home");
            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Content")] Post input)
        {
            var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (user == null || post.OwnerId != user.Id) return Forbid();
            if (DateTime.UtcNow - post.CreatedAtUtc > _editWindow) return RedirectToAction("Index", "Home");
            if (!ModelState.IsValid) return View(input);
            post.Content = input.Content.Trim();
            post.IsEdited = true;
            post.UpdatedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
