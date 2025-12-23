using Microsoft.AspNetCore.Identity;
using System.Globalization;

public class CustomIdentityErrorDescriber : IdentityErrorDescriber
{
    private string Lang =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; // "tr" veya "en"

    public override IdentityError PasswordTooShort(int length) =>
        new IdentityError
        {
            Code = nameof(PasswordTooShort),
            Description = Lang == "en"
                ? $"Password must be at least {length} characters long."
                : $"Parola en az {length} karakter olmalıdır."
        };

    public override IdentityError PasswordRequiresDigit() =>
        new IdentityError
        {
            Code = nameof(PasswordRequiresDigit),
            Description = Lang == "en"
                ? "Password must contain at least one digit (0–9)."
                : "Parola en az bir rakam (0–9) içermelidir."
        };

    public override IdentityError PasswordRequiresLower() =>
        new IdentityError
        {
            Code = nameof(PasswordRequiresLower),
            Description = Lang == "en"
                ? "Password must contain at least one lowercase letter (a–z)."
                : "Parola en az bir küçük harf (a–z) içermelidir."
        };

    public override IdentityError PasswordRequiresUpper() =>
        new IdentityError
        {
            Code = nameof(PasswordRequiresUpper),
            Description = Lang == "en"
                ? "Password must contain at least one uppercase letter (A–Z)."
                : "Parola en az bir büyük harf (A–Z) içermelidir."
        };

    
}
