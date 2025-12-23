using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Http;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ConfirmEmailModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code, string returnUrl = null)
        {
            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(code))
            {
                StatusMessage = lang == "en"
                    ? "Invalid confirmation link."
                    : "Geçersiz onay bağlantısı.";
                return Page();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                StatusMessage = lang == "en"
                    ? $"Unable to load user with ID '{userId}'."
                    : $"'{userId}' kimliğine sahip kullanıcı yüklenemedi.";
                return Page();
            }

            string decodedCode;
            try
            {
                decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch
            {
                StatusMessage = lang == "en"
                    ? "The confirmation link is invalid or has expired."
                    : "Doğrulama bağlantısı geçersiz veya süresi dolmuş.";
                return Page();
            }

            var result = await _userManager.ConfirmEmailAsync(user, decodedCode);
            StatusMessage = result.Succeeded
                ? (lang == "en"
                    ? "Your email has been successfully confirmed. You can now log in."
                    : "E-posta adresiniz başarıyla onaylandı. Giriş yapabilirsiniz.")
                : (lang == "en"
                    ? "Error confirming your email."
                    : "E-posta doğrulanırken bir hata oluştu.");

            return Page();
        }
    }
}
