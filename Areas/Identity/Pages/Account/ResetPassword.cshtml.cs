#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ResetPasswordModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            
            [EmailAddress]
            public string Email { get; set; }

            
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            
            
            public string ConfirmPassword { get; set; }

            
            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (code == null)
            {
                var errorMessage = lang == "en"
                    ? "A code must be supplied for password reset."
                    : "Þifre sýfýrlamak için bir kod saðlanmalýdýr.";
                return BadRequest(errorMessage);
            }

            Input = new InputModel
            {
                Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrWhiteSpace(Input.Email))
                ModelState.AddModelError("Input.Email", lang == "en" ? "Email is required." : "E-posta zorunludur.");

            if (string.IsNullOrWhiteSpace(Input.Password))
                ModelState.AddModelError("Input.Password", lang == "en" ? "Password is required." : "Þifre zorunludur.");

            if (string.IsNullOrWhiteSpace(Input.ConfirmPassword))
                ModelState.AddModelError("Input.ConfirmPassword", lang == "en" ? "Confirm password is required." : "Þifre onayý zorunludur.");

            if (Input.Password != Input.ConfirmPassword)
                ModelState.AddModelError("Input.ConfirmPassword", lang == "en" ? "Passwords do not match." : "Þifreler uyuþmuyor.");

            if (!ModelState.IsValid)
                return Page();

            if (Input.Password != Input.ConfirmPassword)
            {

                var message = lang == "en"
                    ? "The new password and confirmation password do not match."
                    : "Yeni þifre ile onay þifresi uyuþmuyor.";
                ModelState.AddModelError(string.Empty, message);
                return Page();
            }

            // Þifre kontrol
            if (Input.Password.Length < 8 || !Input.Password.Any(char.IsUpper) || !Input.Password.Any(char.IsLower) || !Input.Password.Any(char.IsDigit))
            {
                var error = lang == "en"
                    ? "Password must be at least 8 characters, contain upper and lower case letters, and at least one number."
                    : "Þifre en az 8 karakter olmalý, büyük-küçük harf ve en az bir rakam içermelidir.";
                ModelState.AddModelError(string.Empty, error);
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Güvenlik sebebiyle kullanýcý var mý yok mu göstermiyoruz
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}
