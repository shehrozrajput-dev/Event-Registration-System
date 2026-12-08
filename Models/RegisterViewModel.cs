using System.ComponentModel.DataAnnotations;

namespace Evebt_Registration_System.Models
{
    public class RegisterViewModel
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Please Enter A Valid Length Password.")]
        public string Password { get; set; } = string.Empty;


        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
