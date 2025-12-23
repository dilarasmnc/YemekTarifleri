using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            
            
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrWhiteSpace(Input.Email))
            {
                var hata = lang == "en" ? "Email is required." : "E-posta alaný zorunludur.";
                ModelState.AddModelError("Input.Email", hata);
            }
            else if (!new EmailAddressAttribute().IsValid(Input.Email))
            {
                var hata = lang == "en" ? "Email is not valid." : "Geçerli bir e-posta adresi giriniz.";
                ModelState.AddModelError("Input.Email", hata);
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ResetPassword",
                pageHandler: null,
                values: new { area = "Identity", code },
                protocol: Request.Scheme);

            var subject = lang == "en" ? "Reset Your Password" : "Þifrenizi Sýfýrlayýn";
            var message = lang == "en"
                ? $"You requested a password reset. Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>."
                : $"Þifre sýfýrlama talebinde bulundunuz. Þifrenizi sýfýrlamak için <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>buraya týklayýn</a>.";

            await _emailSender.SendEmailAsync(Input.Email, subject, message);

            return RedirectToPage("./ForgotPasswordConfirmation");
        }

    }
}
