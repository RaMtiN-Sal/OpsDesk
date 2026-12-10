using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OpsDesk.Models;
using OpsDesk.Services;
using System.Security.Claims;

namespace OpsDesk.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly TicketService _tickets;
        public TicketsController(TicketService tickets)
        {
            _tickets = tickets;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var seesAll = User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Technician); 

            var list = await _tickets.ListAsync(userId, seesAll);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View(new CreateTicketInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketInput input)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var id = await _tickets.CreateAsync(input, userId);

                if (id is not null)
                {
                    return RedirectToAction(nameof(Index));
                }


                ModelState.AddModelError(nameof(input.CategoryId), "دستهٔ انتخاب‌شده معتبر نیست.");
            }

            await LoadCategoriesAsync();
            return View(input);
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _tickets.GetActiveCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name));
        }


    }
}
