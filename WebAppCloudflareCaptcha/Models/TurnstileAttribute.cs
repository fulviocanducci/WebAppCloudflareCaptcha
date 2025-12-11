using System.ComponentModel.DataAnnotations;

namespace WebAppCloudflareCaptcha.Models;

public class TurnstileAttribute : ValidationAttribute
{
    private TurnstileValidator? _turnstileValidator;

    #region Constructor
    public TurnstileAttribute() { }

    public TurnstileAttribute(string? errorMessage)
    {
        ErrorMessage = errorMessage;
    }

    public TurnstileAttribute(string errorMessage, TurnstileValidator turnstileValidator) : base(errorMessage)
    {
        _turnstileValidator = turnstileValidator;
    }
    #endregion

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        _turnstileValidator ??= (TurnstileValidator)validationContext.GetService(typeof(TurnstileValidator))!;
        if (value != null && value is string token && string.IsNullOrEmpty(token) == false)
        {
            if (_turnstileValidator != null && _turnstileValidator.ValidateAsync(token).GetAwaiter().GetResult() == false)
            {
                return new ValidationResult(ErrorMessage ?? "Token invalid");
            }
        }
        return ValidationResult.Success;
    }
}
