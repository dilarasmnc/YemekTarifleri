using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace YemekTarifleri.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            IUserStore<IdentityUser> userStore,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            public string UserName { get; set; }
            public string Email { get; set; }
            [DataType(DataType.Password)]
            public string Password { get; set; }
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            ModelState.Remove("Input.UserName");
            ModelState.Remove("Input.Email");
            ModelState.Remove("Input.Password");
            ModelState.Remove("Input.ConfirmPassword");

            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrWhiteSpace(Input.UserName))
                ModelState.AddModelError("Input.UserName", lang == "en" ? "Username is required." : "Kullanıcı adı zorunludur.");

            if (string.IsNullOrWhiteSpace(Input.Email))
                ModelState.AddModelError("Input.Email", lang == "en" ? "Email is required." : "E-posta alanı zorunludur.");
            else if (!new EmailAddressAttribute().IsValid(Input.Email))
                ModelState.AddModelError("Input.Email", lang == "en" ? "Invalid email address." : "Geçerli bir e-posta adresi girin.");

            if (string.IsNullOrWhiteSpace(Input.Password))
                ModelState.AddModelError("Input.Password", lang == "en" ? "Password is required." : "Şifre zorunludur.");

            if (string.IsNullOrWhiteSpace(Input.ConfirmPassword))
                ModelState.AddModelError("Input.ConfirmPassword", lang == "en" ? "Please confirm your password." : "Şifrenizi onaylayın.");

            if (!string.IsNullOrWhiteSpace(Input.Password) &&
                !string.IsNullOrWhiteSpace(Input.ConfirmPassword) &&
                Input.Password != Input.ConfirmPassword)
            {
                ModelState.AddModelError("Input.ConfirmPassword", lang == "en" ? "Passwords do not match." : "Şifreler eşleşmiyor.");
            }

            if (!string.IsNullOrWhiteSpace(Input.Password))
            {
                if (Input.Password.Length < 8 || !Input.Password.Any(char.IsUpper) || !Input.Password.Any(char.IsLower) || !Input.Password.Any(char.IsDigit))
                {
                    var msg = lang == "en"
                        ? "Password must be at least 8 characters, contain upper and lower case letters, and at least one number."
                        : "Şifre en az 8 karakter uzunluğunda, büyük-küçük harf ve en az bir rakam içermelidir.";
                    ModelState.AddModelError("Input.Password", msg);
                }
            }

            if (!ModelState.IsValid)
                return Page();

            var existingUser = await _userManager.FindByEmailAsync(Input.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Input.Email", lang == "en" ? "This email address is already in use." : "Bu e-posta adresi zaten kullanılmakta.");
                return Page();
            }
            var existingUserName = await _userManager.FindByNameAsync(Input.UserName);
            if (existingUserName != null)
            {
                ModelState.AddModelError("Input.UserName", lang == "en" ? "This username is already taken." : "Bu kullanıcı adı zaten alınmış");
                return Page();
            }
            var user = CreateUser();
            await _userStore.SetUserNameAsync(user, Input.UserName, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("Yeni kullanıcı oluşturuldu.");

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code = code, returnUrl },
                    protocol: Request.Scheme);

                try
                {
                    await _emailSender.SendEmailAsync(
                        Input.Email,
                        lang == "en" ? "Confirm your email" : "E-posta adresinizi onaylayın",
                        lang == "en"
                            ? $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>."
                            : $"Lütfen hesabınızı <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>buraya tıklayarak</a> onaylayın."
                    );

                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });
                }
                catch (Exception)
                {
                    await _userManager.DeleteAsync(user);

                    var failMessage = lang == "en"
                        ? "There was a problem sending the confirmation email. Please try again later."
                        : "Onay e-postası gönderilirken bir hata oluştu. Lütfen daha sonra tekrar deneyin.";

                    ModelState.AddModelError(string.Empty, failMessage);
                    return Page();
                }
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException($"'{nameof(IdentityUser)}' nesnesi oluşturulamadı.");
            }
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("E-posta desteği olan bir kullanıcı mağazası gereklidir.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}
