using Microsoft.AspNetCore.Identity;

namespace TequalisRestaurent.Models
{
    public class ApplicationUser:IdentityUser
    {
        ICollection<Order> Orders { get; set; }
    }
}
