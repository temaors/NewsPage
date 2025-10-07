using System.ComponentModel.DataAnnotations;

namespace PRAS.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_EmailRequired")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_PasswordRequired")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_EmailRequired")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_PasswordRequired")]
    [StringLength(100, MinimumLength = 6, ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_PasswordLength")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_ConfirmPasswordRequired")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessageResourceType = typeof(PRAS.Web.Resources.SharedResource), ErrorMessageResourceName = "Validation_PasswordsDoNotMatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}


