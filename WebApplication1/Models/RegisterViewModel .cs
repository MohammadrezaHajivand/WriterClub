using System.ComponentModel.DataAnnotations;

namespace WritersClub.UI.Models;

public class RegisterViewModel
{
    [Required]
    public string FullName { get; set; }
    [Required]
    [EmailAddress]
    public string Username { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "Password and confirmation password not match.")]
    public string ConfirmPassword { get; set; }
}
