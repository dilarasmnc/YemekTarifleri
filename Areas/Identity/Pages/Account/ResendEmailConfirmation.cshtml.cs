using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResendEmailConfirmationModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ResendEmailConfirmationModel(UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                var errorMsg = lang == "en"
                    ? "If your account exists, a confirmation email has been sent."
                    : "Eðer hesabýnýz varsa, onay e-postasý gönderildi.";
                ModelState.AddModelError(string.Empty, errorMsg);
                return Page();
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { userId = userId, code = code },
                protocol: Request.Scheme);

            var subject = lang == "en"
                ? "Confirm your email"
                : "E-posta adresinizi onaylayýn";

            var message = lang == "en"
                ? $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>."
                : $"Lütfen hesabýnýzý onaylamak için <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>buraya týklayýn</a>.";

            await _emailSender.SendEmailAsync(Input.Email, subject, message);

            var statusMsg = lang == "en"
                ? "Verification email sent. Please check your email."
                : "Doðrulama e-postasý gönderildi. Lütfen e-postanýzý kontrol edin.";

            ModelState.AddModelError(string.Empty, statusMsg);
            return Page();
        }
    }
}
