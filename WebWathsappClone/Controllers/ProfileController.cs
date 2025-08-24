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
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }


        [Route("Profile/Index/{userId?}")]
        public async Task<IActionResult> Index(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Show current user's profile
            }
            var user = await _context.Users
                        .Include(u => u.Contacts)
                        .SingleOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return NotFound();
            }



            return View(user);
        }






        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(currentUserId);
            return View(user);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(ApplicationUser user)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Verify the edited user matches the current user
            if (user.Id != currentUserId)
            {
                return Forbid(); // Or handle unauthorized edit attempt
            }

            ViewBag.User = await _context.Users.ToListAsync();
            if (ModelState.IsValid)
            {

                var existingUser = await _context.Users.FindAsync(user.Id);
                if (existingUser == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    ViewBag.User = await _context.Users.ToListAsync();

                    return View(user);
                }



                if (user.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + user.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await user.ImageFile.CopyToAsync(fileStream);
                    }
                    user.ProfilePictureUrl = uniqueFileName;
                }
                else
                {
                    // If no new image was uploaded, keep the existing profile picture URL
                    user.ProfilePictureUrl = existingUser.ProfilePictureUrl;
                }

                existingUser.FullName = user.FullName;
                existingUser.ProfilePictureUrl = user.ProfilePictureUrl;

                try
                {
                    _context.Users.Update(existingUser);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Profile", new { userId = existingUser.Id });

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.GetBaseException().Message}");
                    Console.WriteLine("\n\n\n\nAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA\n\n\n\n");
                    ViewBag.User = await _context.Users.ToListAsync();

                    return View(user);
                }
            }
            return View(user);
        }


        public async Task<IActionResult> AddToContact(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is required.");
            }
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUser = await _context.Users
                .Include(u => u.Contacts)
                .SingleOrDefaultAsync(u => u.Id == currentUserId);
            if (currentUser == null)
            {
                return NotFound("Current user not found.");
            }
            var contactUser = await _context.Users
                .Include(u => u.Contacts)
                .SingleOrDefaultAsync(u => u.Id == userId);
            if (contactUser == null)
            {
                return NotFound("Contact user not found.");
            }
            // Check if the contact already exists
            if (currentUser.Contacts.Any(c => c.ContactUserId == contactUser.Id) 
                || contactUser.Contacts.Any(c => c.ContactUserId == currentUser.Id))
            {
                return BadRequest("This user is already in your contacts.");
            }
            _context.Contacts.AddRange(
                new UserContact
                    {
                        OwnerId = currentUser.Id,
                        ContactUserId = contactUser.Id
                    },
                new UserContact
                    {
                        OwnerId = contactUser.Id,
                        ContactUserId = currentUser.Id
                }

            );
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { userId = userId });
        }




        public async Task<IActionResult> RemoveFromContact(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is required.");
            }
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUser = await _context.Users
                .Include(u => u.Contacts)
                .SingleOrDefaultAsync(u => u.Id == currentUserId);
            if (currentUser == null)
            {
                return NotFound("Current user not found.");
            }
            var contactUser = await _context.Users
                .Include(u => u.Contacts)
                .SingleOrDefaultAsync(u => u.Id == userId);
            if (contactUser == null)
            {
                return NotFound("Contact user not found.");
            }
            // Remove the contact
            if (!(currentUser.Contacts.Any(c => c.ContactUserId == contactUser.Id)
               || contactUser.Contacts.Any(c => c.ContactUserId == currentUser.Id)))
            {
                return BadRequest("This user is already in your contacts.");
            }

            var contactToRemove = await _context.Contacts
                .Where(c => (c.OwnerId == currentUser.Id && c.ContactUserId == contactUser.Id) ||
                            (c.OwnerId == contactUser.Id && c.ContactUserId == currentUser.Id))
                .ToListAsync();
            if (contactToRemove.Count == 0)
            {
                return NotFound("Contact not found.");
            }
            _context.Contacts.RemoveRange(contactToRemove);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { userId = userId });

        }
    }
}
