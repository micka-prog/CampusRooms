using CampusRooms.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusRooms.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // GET /users: every user and their roles
        [HttpGet("users")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Users";
            List<IdentityUser> users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            List<UserRoleViewModel> model = new();
            foreach (IdentityUser user in users)
            {
                IList<string> roles = await _userManager.GetRolesAsync(user);
                model.Add(new UserRoleViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? "",
                    Roles = roles.ToList()
                });
            }

            return View(model);
        }

        // POST /users/{id}/role: add or remove Staff / Admin role
        [HttpPost("users/{id}/role")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRole(string id, string role)
        {
            if (role != "Admin" && role != "Staff")
            {
                return BadRequest();
            }

            IdentityUser? user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.RemoveFromRoleAsync(user, role);
                TempData["Message"] = $"Removed {role} from {user.Email}";
            }
            else
            {
                await _userManager.AddToRoleAsync(user, role);
                TempData["Message"] = $"Added {role} to {user.Email}";
            }

            return RedirectToAction("Index");
        }
    }
}