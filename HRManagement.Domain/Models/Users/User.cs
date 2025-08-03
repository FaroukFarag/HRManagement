using Microsoft.AspNetCore.Identity;

namespace HRManagement.Domain.Models.Users;

public class User : IdentityUser<int>
{
    public virtual ICollection<IdentityUserRole<int>> UserRoles { get; set; } = default!;
}
