
using Microsoft.AspNetCore.Identity;

namespace Store.Domain.Entities.Identities
{
    public class AppUser : IdentityUser
    {
        public string DisplayName { get; set; }
        public Address Address { get; set; }
    }
}
