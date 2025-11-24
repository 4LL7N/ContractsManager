using ContactsManager.Core.Domain.IdentityEntities;
using ContactsManager.Core.DTO;
using ContactsManager.Core.Enums;
using CRUDExample.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ContractsManager.UI.Controllers
{
    //[Route("[controller]/[action]")]
    
    //With this, Authorize attributr does not work
    [AllowAnonymous]

    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        // custom authorize (added in cofigure service)
        [Authorize("NotAuthenticated")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Authorize("NotAuthenticated")]
        //solves XSRF issue by validating token, adding hidden field in form automatically
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            //TO DO:Store user registration details into Identity database
            //Check for validation errors
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(v => v.ErrorMessage);
                return View(registerDTO);
            }

            ApplicationUser newUser = new ApplicationUser
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.Phone,
                PersonName = registerDTO.PersonName
            };
            IdentityResult result = await _userManager.CreateAsync(newUser, registerDTO.Password!);
            if (!result.Succeeded)
            {
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("Register", error.Description);
                }
                ViewBag.Errors = result.Errors.Select(e => e.Description);
                return View(registerDTO);
            }

            //create role
            if (_roleManager.FindByNameAsync(registerDTO.UserType.ToString()).Result == null)
            {
                ApplicationRole Role = new ApplicationRole
                {
                    Name = registerDTO.UserType.ToString(),
                };
                IdentityResult roleResult = await _roleManager.CreateAsync(Role);
            }

            if (registerDTO.UserType == UserTypeOptions.Admin)
            {
                //create admin role
                if(_roleManager.FindByNameAsync(UserTypeOptions.Admin.ToString()).Result == null)
                {
                    ApplicationRole adminRole = new ApplicationRole
                    {
                        Name = UserTypeOptions.Admin.ToString(),
                    };
                    IdentityResult roleResult = await _roleManager.CreateAsync(adminRole);
                }
                //add new user to admin role
                await _userManager.AddToRoleAsync(newUser, UserTypeOptions.Admin.ToString());
            }
            else
            {
                //add new user to user role
                await _userManager.AddToRoleAsync(newUser, UserTypeOptions.User.ToString());
            }

            await _signInManager.SignInAsync(newUser, isPersistent: false);
            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }

        [HttpGet]
        [Authorize("NotAuthenticated")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Authorize("NotAuthenticated")]
        public async Task<IActionResult> Login(LoginDTO loginDTO, string ReturnUrl)
        {
            //TO DO:Store user registration details into Identity database
            //Check for validation errors
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(v => v.ErrorMessage);
                return View(loginDTO);
            }


            var result = await _signInManager.PasswordSignInAsync(loginDTO.Email!, loginDTO.Password!, isPersistent: false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {

                ModelState.AddModelError("Login", "Invalid email or password");

                return View(loginDTO);
            }
            ApplicationUser? user = await _userManager.FindByEmailAsync(loginDTO.Email!);
            if (user != null) {
                if (await _userManager.IsInRoleAsync(user, UserTypeOptions.Admin.ToString()))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
            }
            if (result.IsLockedOut)
            {
                ModelState.AddModelError("Login", "User account is locked out.");
                return View(loginDTO);
            }
            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }
            return RedirectToAction(nameof(PersonsController.Index), "Persons");

        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }

        public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Json(true);//valid
            }
            else
            {
                return Json(false);//invalid
            }
        }
    }
}
