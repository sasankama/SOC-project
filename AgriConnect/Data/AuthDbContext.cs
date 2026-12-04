using AgriConnect.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data
{
    public class AuthDbContext(DbContextOptions<AuthDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
    }
}
