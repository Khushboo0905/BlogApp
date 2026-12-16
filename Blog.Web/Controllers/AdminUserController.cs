using Blog.Web.Models.ViewModels;
using Blog.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminUserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<IdentityUser> _userManager;
        public AdminUserController(IUserRepository userRepository, UserManager<IdentityUser> userManager)
        {
            this._userRepository = userRepository;
            this._userManager = userManager;
        }

        // GET: List users
        [HttpGet]
        public async Task<IActionResult> List(string? searchQuery = null)
        {
            var users = await _userRepository.GetAll(searchQuery);

            var userViewModel = new UserViewModel
            {
                Users = users.Select(u => new User
                {
                    Id = Guid.Parse(u.Id),
                    Username = u.UserName,
                    Email = u.Email
                }).ToList()
            };

            return View(userViewModel);
        }

        // POST: Create user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel request)
        {
            if (!ModelState.IsValid)
            {
                // Return same view with errors and current user list
                var users = await _userRepository.GetAll(null); // ignore searchQuery here
                request.Users = users.Select(u => new User
                {
                    Id = Guid.Parse(u.Id),
                    Username = u.UserName,
                    Email = u.Email
                }).ToList();

                // Pass a flag to show the modal
                ViewBag.ShowModal = true;

                return View("List", request);
            }

            var identityUser = new IdentityUser
            {
                UserName = request.Username,
                Email = request.Email,
            };

            var identityResult = await _userManager.CreateAsync(identityUser, request.Password);

            if (identityResult.Succeeded)
            {
                var roles = new List<string> { "User" };
                if (request.AdminRoleCheckBox)
                    roles.Add("Admin");

                await _userManager.AddToRolesAsync(identityUser, roles);

                return RedirectToAction("List");
            }

            // If creation fails, show errors in ModelState
            foreach (var error in identityResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            // Reload users
            var allUsers = await _userRepository.GetAll(null);
            request.Users = allUsers.Select(u => new User
            {
                Id = Guid.Parse(u.Id),
                Username = u.UserName,
                Email = u.Email
            }).ToList();

            ViewBag.ShowModal = true;
            return View("List", request);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user is not null)
            {
                var identityResult = await _userManager.DeleteAsync(user);
                if (identityResult.Succeeded)
                {
                    return RedirectToAction("List", "AdminUser");
                }
            }
            return View();
        }
    }
}
