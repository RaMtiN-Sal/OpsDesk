using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpsDesk.Services;
using System.Security.Claims;

namespace OpsDesk.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserAdminService _users;
        public UsersController(UserAdminService users)
        {
            _users = users;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _users.ListUsersAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRole(string id, string role)
        {
            var actingAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _users.SetRoleAsync(id,role, actingAdminId);
            var message = result switch
            {
                SetRoleResult.Success => "نقش کاربر تغییر کرد.",
                SetRoleResult.UserNotFound => "کاربر پیدا نشد.",
                SetRoleResult.InvalidRole => "نقش انتخاب‌شده معتبر نیست.",
                SetRoleResult.CannotChangeOwnRole => "نقش خودتان را نمی‌توانید تغییر دهید.",
                SetRoleResult.CannotRemoveLastAdmin => "نمی‌توانید نقش آخرین ادمین را تغییر دهید.",
                _ => "خطای نامشخص."
            };

            TempData[result == SetRoleResult.Success ? "Success" : "Error"] = message;
            return RedirectToAction(nameof(Index));

        }
    }
}
