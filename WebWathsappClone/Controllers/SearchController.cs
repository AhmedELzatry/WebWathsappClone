using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebWathsappClone.Data;
using WebWathsappClone.Models;

namespace WebWathsappClone.Controllers
{
    [Authorize]
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SearchController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        public async Task<IActionResult> Index(string searchString)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(searchString))
            {
                var users = await _context.Contacts
                    .Include(c => c.ContactUser)
                    .Where(c => c.OwnerId == userId && c.ContactUser.FullName.ToLower().Contains(searchString.ToLower())
                             || c.OwnerId == userId && c.ContactUser.UserName.ToLower().Contains(searchString.ToLower()))
                    .Select(c => c.ContactUser)
                    .Select(u => new {
                        id = u.Id,
                        fullName = u.FullName,
                        userName = u.UserName,
                        profilePictureUrl = string.IsNullOrEmpty(u.ProfilePictureUrl) ? "defaultprofilepicture.jpg" : u.ProfilePictureUrl
                    })
                    .ToListAsync();

                return Json(users);
            }
            return Json(new List<object>());
        }

        public async Task<IActionResult> AddContact(string searchString)
        {
            if (!string.IsNullOrEmpty(searchString))
            {
                var users = await _context.Users
                    .Where(u => u.FullName.ToLower().Contains(searchString.ToLower())
                             || u.UserName.ToLower().Contains(searchString.ToLower()))
                    .Select(u => new {
                        id = u.Id,
                        fullName = u.FullName,
                        userName = u.UserName,
                        profilePictureUrl = string.IsNullOrEmpty(u.ProfilePictureUrl) ? "defaultprofilepicture.jpg" : u.ProfilePictureUrl
                    })
                    .ToListAsync();

                return Json(users);
            }
            return Json(new List<object>());
        }

    }
}
