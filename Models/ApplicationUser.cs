using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Evebt_Registration_System.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string fullName { get; set; } = string.Empty;

    }
}
