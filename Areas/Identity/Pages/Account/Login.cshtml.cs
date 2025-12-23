using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<IdentityUser> signInManager,
                          UserManager<IdentityUser> userManager,
                          ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            
            
            public string Identifier { get; set; }

            
            [DataType(DataType.Password)]
            
            public string Password { get; set; }

            
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrWhiteSpace(Input.Identifier))
            {
                ModelState.AddModelError("Input.Identifier", lang == "en" ? "Username or Email is required." : "Kullanıcı adı veya e-posta zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(Input.Password))
            {
                ModelState.AddModelError("Input.Password", lang == "en" ? "Password is required." : "Şifre zorunludur.");
            }

            if (!ModelState.IsValid)
                return Page();

            var user = Input.Identifier.Contains("@")
                ? await _userManager.FindByEmailAsync(Input.Identifier)
                : await _userManager.FindByNameAsync(Input.Identifier);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, lang == "en" ? "Invalid login attempt." : "Geçersiz giriş denemesi.");
                return Page();
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                ModelState.AddModelError(string.Empty, lang == "en"
                    ? "You must confirm your email address before logging in."
                    : "Giriş yapmadan önce e-posta adresinizi onaylamanız gerekiyor.");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, Input.Password, Input.RememberMe, false);

            if (result.Succeeded)
            {
                _logger.LogInformation("Kullanıcı giriş yaptı.");
                return LocalRedirect(returnUrl ?? "/");
            }

            ModelState.AddModelError(string.Empty, lang == "en" ? "Invalid login attempt." : "Geçersiz giriş denemesi.");
            return Page();
        }
    }


}

