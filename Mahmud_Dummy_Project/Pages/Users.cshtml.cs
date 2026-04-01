using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mahmud_Dummy_Project.Data;
using Mahmud_Dummy_Project.Models;

namespace Mahmud_Dummy_Project.Pages
{
    public class UsersModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public UsersModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<User> Users { get; set; } = new List<User>();
        
        [BindProperty]
        public User NewUser { get; set; } = new();

        public async Task OnGetAsync()
        {
            Users = _context.Users.OrderByDescending(u => u.CreatedAt).ToList();
            await Task.CompletedTask;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Users = _context.Users.OrderByDescending(u => u.CreatedAt).ToList();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(NewUser.Name))
            {
                ModelState.AddModelError("NewUser.Name", "Name is required");
                Users = _context.Users.OrderByDescending(u => u.CreatedAt).ToList();
                return Page();
            }

            if (NewUser.Height <= 0)
            {
                ModelState.AddModelError("NewUser.Height", "Height must be a positive number");
                Users = _context.Users.OrderByDescending(u => u.CreatedAt).ToList();
                return Page();
            }

            NewUser.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(NewUser);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
