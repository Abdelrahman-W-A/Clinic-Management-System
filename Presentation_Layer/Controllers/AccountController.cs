using Application_Layer.DTOs.AccountDTOs;
using Application_Layer.Services_Contracts;
using Domain_Layer.Common;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Presentation_Layer.ViewModels.AccountViewModels;
using System.Numerics;
using System.Security.Claims;

namespace Presentation_Layer.Controllers
{
    public class AccountController(IAccountSerivces accountSerivces, IEmailService emailService, IHttpContextAccessor _httpContextAccessor) : Controller
    {

        #region DI Properties
        private readonly IAccountSerivces _accountSerivces = accountSerivces;
        private readonly IEmailService _emailService = emailService;
        #endregion

        #region Index (Sign In)
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel loginViewModel)
        {
            if (loginViewModel.Email == null || loginViewModel.Password == null)
            {
                TempData["ErrorMessage"] = "Invalid login attempt.";
                return View(loginViewModel);
            }

            var loginDTO = new LoginDTO
            {
                Email = loginViewModel.Email.ToLower(),
                Password = loginViewModel.Password,
            };

            var result = await _accountSerivces.LoginAsync(loginDTO);

            if (!result)
            {
                TempData["ErrorMessage"] = "Invalid email or password or In Active User or Deleted User.";
                return View(loginViewModel);
            }

            var user = await _accountSerivces.FindByEmailAsync(loginViewModel.Email.ToLower());

            if (user == null)
            {
                TempData["ErrorMessage"] = "Invalid email or password or In Active User or Deleted User.";
                return View(loginViewModel);
            }

            loginDTO.Id = user.Id;

            // Create Claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Email)
    };

            // Create Identity
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Create Principal
            var principal = new ClaimsPrincipal(identity);

            // Sign in
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Clinic", new { id = user.Id });
        }
        #endregion

        #region Create Account
        [AllowAnonymous]
        [HttpGet]
        public IActionResult CreateAccount()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CreateAccountAsync(CreateAccountViewModel createAccountViewModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Failed To Create Account.";
                return View(createAccountViewModel);
            }

            var createAccountDTO = new CreateAccountDTO
            {
                Name = createAccountViewModel.Name,
                Email = createAccountViewModel.Email,
                Password = createAccountViewModel.Password,
                PhoneNumber = createAccountViewModel.PhoneNumber
            };

            var result = await _accountSerivces.CreateAccountAsync(createAccountDTO);
            if (result == -1)
            {
                TempData["ErrorMessage"] = "Date of Birth should be greater than the current date.";
                return View(createAccountViewModel);
            }

            if (result == -2)
            {
                TempData["ErrorMessage"] = "This Email or Phone Number Already Exists.";
                return View(createAccountViewModel);
            }

            TempData["SuccessMessage"] = "Account Created Successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Forget Password
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        #endregion

        #region Send Reset Password Link
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> SendResetPasswordLink(ForgotPasswordViewModel forgotPasswordViewModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid email address.";
                return View("ForgotPassword", forgotPasswordViewModel);
            }
            var user = await _accountSerivces.FindByEmailAsync(forgotPasswordViewModel.Email.ToString());
            if (user == null)
            {
                TempData["ErrorMessage"] = "Invalid email address.";
                return View("ForgotPassword", forgotPasswordViewModel);
            }


            var token = await _accountSerivces.GeneratePasswordResetTokenAsync(user);
            var ResetPasswordLink = Url.Action("ResetPassword", "Account", new { email = forgotPasswordViewModel.Email, token }, Request.Scheme);
            var email = new Email()
            {
                To = forgotPasswordViewModel.Email.ToString(),
                Subject = "Reset Your Password",
                Body = ResetPasswordLink ?? "An Error Has Occurred While Generating The Reset Password Link. Please Try Again Later."
            };
            _emailService.SendEmail(email);
            return RedirectToAction(nameof(CheckYourInbox));
        }
        #endregion

        #region Check Your Inbox
        [AllowAnonymous]
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        #endregion

        #region Reset Password
        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(resetPasswordViewModel);
            }

            string email = TempData["email"] as string ?? string.Empty;
            string token = TempData["token"] as string ?? string.Empty;

            var result = await _accountSerivces.ResetPasswordAsync(email, token, resetPasswordViewModel.NewPassword);
            if (result)
            {
                TempData["SuccessMessage"] = "Password has been reset successfully & You can login now.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to reset password. The token may be invalid or expired.");
            return View(nameof(ResetPassword), resetPasswordViewModel);
        }
        #endregion

        #region Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext == null)
                return RedirectToAction(nameof(Index));

            await httpContext.SignOutAsync();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Users Management

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = (await _accountSerivces.GetAllUsersAsync())?.OrderByDescending(u => u.IsActive);

            if (users == null)
                return View(new List<UserDetailsDTO>());

            return View(users);
        }

        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var user = await _accountSerivces.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Cannot Find That User.";
                return RedirectToAction(nameof(Users));
            }
            return View(user);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _accountSerivces.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Cannot Find That User.";
                return RedirectToAction(nameof(Users));
            }

            var userUpdatedDTO = new EditAccountViewModel()
            {
                Id = id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive,
                RowVersion = Convert.ToBase64String(user.RowVersion),
                PhoneNumber = user.PhoneNumber
            };

            return View(userUpdatedDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditAccountViewModel editAccountViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Failed To update.";
                    return View(editAccountViewModel);
                }

                var users = await _accountSerivces.GetAllUsersAsync();
                var user = await _accountSerivces.GetUserByIdAsync(id);

                if (user == null)
                {
                    TempData["ErrorMessage"] = "Cannot Find That User.";
                    return RedirectToAction(nameof(Users));
                }

                var userUpdatedDTO = new UpdateAccountDTO()
                {
                    Name = editAccountViewModel.Name,
                    Email = editAccountViewModel.Email,
                    IsActive = editAccountViewModel.IsActive,
                    RowVersion = Convert.FromBase64String(editAccountViewModel.RowVersion),
                    PhoneNumber = editAccountViewModel.PhoneNumber
                };

                var wantedUsers = users?.Where(f => f.Email != user?.Email);

                if (wantedUsers == null)
                    wantedUsers = new List<UserDetailsDTO>();

                foreach (var u in wantedUsers)
                    if (userUpdatedDTO.Email == u.Email)
                    {
                        TempData["ErrorMessage"] = "This Email Already Exists and failed to update.";
                        return View(editAccountViewModel);
                    }

                var result = await _accountSerivces.UpdateAccount(id, userUpdatedDTO);
                if (result == -1 || result == 0)
                {
                    TempData["ErrorMessage"] = "Failed To update.";
                    return View(editAccountViewModel);
                }

                TempData["SuccessMessage"] = "Profile is Updated Successfully.";
                return RedirectToAction("Users", "Account", new { id = id });
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] =
        "This User was modified by another user. Please reload the page and try again.";

                return RedirectToAction(nameof(Users));

            }
        }
        #endregion

        #region Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var user = await _accountSerivces.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Failed To Delete That User.";
                return RedirectToAction(nameof(Users));
            }

            var result = await _accountSerivces.DeleteUserAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "User is Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Failed To Delete That User.";

            return RedirectToAction(nameof(Users));
        }
        #endregion
    }
}
