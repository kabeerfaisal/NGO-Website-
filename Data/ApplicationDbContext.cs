using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GiveAID.Models;

namespace GiveAID.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<DonationCause> DonationCauses { get; set; }
        public DbSet<NGO> NGOs { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<ContactQuery> ContactQueries { get; set; }
        public DbSet<EventProgram> EventPrograms { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }
    }
}
