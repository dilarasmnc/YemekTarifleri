// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace YemekTarifleri.Areas.Identity.Pages.Account.Manage
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<ChangePasswordModel> _logger;

        public ChangePasswordModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<ChangePasswordModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        
        [BindProperty]
        public InputModel Input { get; set; }

        
        [TempData]
        public string StatusMessage { get; set; }

        
        public class InputModel
        {
           
            
            [DataType(DataType.Password)]
            
            public string OldPassword { get; set; }

           
            
            [DataType(DataType.Password)]
            
            public string NewPassword { get; set; }

           
            [DataType(DataType.Password)]
            
            
            public string ConfirmPassword { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {

            var lang = HttpContext.Session.GetString("lang") ?? "tr";

            if (string.IsNullOrWhiteSpace(Input.OldPassword))
            {
                var msg = lang == "en" ? "Old password is required." : "Mevcut şifre alanı zorunludur.";
                ModelState.AddModelError("Input.OldPassword", msg);
            }

            if (string.IsNullOrWhiteSpace(Input.NewPassword))
            {
                var msg = lang == "en" ? "New password is required." : "Yeni şifre alanı zorunludur.";
                ModelState.AddModelError("Input.NewPassword", msg);
            }

            if (string.IsNullOrWhiteSpace(Input.ConfirmPassword))
            {
                var msg = lang == "en" ? "Please confirm your new password." : "Yeni şifreyi onaylama alanı zorunludur.";
                ModelState.AddModelError("Input.ConfirmPassword", msg);
            }

            if (!ModelState.IsValid)
                return Page();

            if (Input.NewPassword != Input.ConfirmPassword)
            {
                
                var message = lang == "en"
                    ? "The new password and confirmation password do not match."
                    : "Yeni şifre ile onay şifresi uyuşmuyor.";
                ModelState.AddModelError(string.Empty, message);
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(user, Input.OldPassword, Input.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                foreach (var error in changePasswordResult.Errors)
                {
                    var description = error.Description;

                    // 🌐 Hata mesajı dil dönüşümü
                    if (lang == "tr")
                    {
                        if (description.Contains("Passwords must be at least"))
                            description = "Parola en az 8 karakter uzunluğunda olmalıdır.";
                        else if (description.Contains("Passwords must have at least one uppercase"))
                            description = "Parola en az bir büyük harf içermelidir.";
                        else if (description.Contains("Passwords must have at least one lowercase"))
                            description = "Parola en az bir küçük harf içermelidir.";
                        else if (description.Contains("Passwords must have at least one digit"))
                            description = "Parola en az bir rakam içermelidir.";
                        else if (description.Contains("Incorrect password."))
                            description = "Mevcut şifre yanlış.";
                        else if (description.Contains("does not match"))
                            description = "Yeni şifre ve onay şifresi eşleşmiyor.";
                    }

                    ModelState.AddModelError(string.Empty, description);
                }

                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);
            _logger.LogInformation("User changed their password successfully.");
            StatusMessage = lang == "en"
                ? "Your password has been changed successfully."
                : "Şifreniz başarıyla değiştirildi.";

            return RedirectToPage();
        }

    }
}
