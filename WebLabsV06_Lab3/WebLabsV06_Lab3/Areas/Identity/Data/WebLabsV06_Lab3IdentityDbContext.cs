using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebLabsV06_Lab3.Areas.Identity.Data;

public class WebLabsV06_Lab3IdentityDbContext : IdentityDbContext<IdentityUser>
{
    public WebLabsV06_Lab3IdentityDbContext(DbContextOptions<WebLabsV06_Lab3IdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
