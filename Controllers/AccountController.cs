using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SafeCamAdminPanel.Data;
using SafeCamAdminPanel.Models;
using SafeCamAdminPanel.ViewModel;

namespace SafeCamAdminPanel.Controllers
{
    public class AccountController : Controller
    {
        private UserManager<AppUser> _userManager { get; }
        public SignInManager<AppUser> _signInManager { get; }
        public RoleManager<IdentityRole> _roleManager { get; }
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            AppUser newUser = new AppUser
            {
                FullName = user.FullName,
                UserName = user.Username,
                Email = user.Email,

            };

            IdentityResult identityResult = await _userManager.CreateAsync(newUser, user.Password);
            if (!identityResult.Succeeded)
            {
                foreach (IdentityError err in identityResult.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
                return View(user);
            }
            await _signInManager.SignInAsync(newUser, true);
            await _userManager.AddToRoleAsync(newUser, "Member");
            return RedirectToAction("Index", "Home");

        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            AppUser? existUser= await _userManager.FindByEmailAsync(user.Email);
            if (existUser == null)
            {
                ModelState.AddModelError("", "Username or password is incorret");
                return View(user);
            }
            var signInResult=await _signInManager.PasswordSignInAsync(existUser,user.Password,true,true);
            if (signInResult.IsLockedOut)
            {
                ModelState.AddModelError("", "Try again Later");
                return View(user);
            }
            if(!signInResult.Succeeded)
            {
                ModelState.AddModelError("", "Username or password is incorrect");
                return View(user);
            }
            await _signInManager.SignInAsync(existUser, true);
            await _userManager.UpdateAsync(existUser);
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult>CreateRole()
        {
            if(!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

              if(!await _roleManager.RoleExistsAsync("Member"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Member"));
            }

            return Content("Fid");
        }
    }
}
