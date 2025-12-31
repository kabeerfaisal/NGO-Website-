using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GiveAID.Models;
using System.Collections.Generic;
using System.Linq;

namespace GiveAID.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create Roles
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create Admin User
            var adminEmail = "admin@giveaid.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "User"
                };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Seed/Update Donation Causes
            var existingCauses = await context.DonationCauses.ToListAsync();
            var causesToSeed = new List<DonationCause>
            {
                new DonationCause
                {
                    Title = "Children Education",
                    Description = "Support education for underprivileged children. Your donation helps provide books, uniforms, and school supplies.",
                    ImageUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?auto=format&fit=crop&q=80&w=800",
                    TargetAmount = 100000,
                    RaisedAmount = 35000
                },
                new DonationCause
                {
                    Title = "Women Empowerment",
                    Description = "Empower women through skill development programs and entrepreneurship training.",
                    ImageUrl = "https://images.unsplash.com/photo-1573164713714-d95e436783a9?auto=format&fit=crop&q=80&w=800",
                    TargetAmount = 75000,
                    RaisedAmount = 28000
                },
                new DonationCause
                {
                    Title = "Healthcare for Elderly",
                    Description = "Provide medical care and support for elderly citizens who cannot afford healthcare.",
                    ImageUrl = "https://images.unsplash.com/photo-1581578731522-745d05db1409?auto=format&fit=crop&q=80&w=800",
                    TargetAmount = 120000,
                    RaisedAmount = 45000
                },
                new DonationCause
                {
                    Title = "Support for Disabled",
                    Description = "Help disabled individuals with mobility aids, therapy, and rehabilitation services.",
                    ImageUrl = "https://images.unsplash.com/photo-1534723328310-e82dad3ee43f?auto=format&fit=crop&q=80&w=800",
                    TargetAmount = 90000,
                    RaisedAmount = 32000
                },
                new DonationCause
                {
                    Title = "Youth Development",
                    Description = "Programs for youth skill development, sports, and leadership training.",
                    ImageUrl = "https://images.unsplash.com/photo-1517486808906-6ca8b3f04846?auto=format&fit=crop&q=80&w=800",
                    TargetAmount = 60000,
                    RaisedAmount = 20000
                }
            };

            if (!existingCauses.Any())
            {
                context.DonationCauses.AddRange(causesToSeed);
            }
            else
            {
                // Update existing ones if they have old local paths
                foreach (var cause in existingCauses)
                {
                    if (cause.ImageUrl != null && cause.ImageUrl.StartsWith("/images/"))
                    {
                        var matchingSeed = causesToSeed.FirstOrDefault(c => c.Title == cause.Title);
                        if (matchingSeed != null)
                        {
                            cause.ImageUrl = matchingSeed.ImageUrl;
                        }
                    }
                }
            }
            await context.SaveChangesAsync();

            // Seed/Update Partners
            var existingPartners = await context.Partners.ToListAsync();
            var partnersToSeed = new List<Partner>
            {
                new Partner { Name = "Global Foundation", LogoUrl = "https://logo.clearbit.com/unicef.org", WebsiteUrl = "https://unicef.org" },
                new Partner { Name = "Community Trust", LogoUrl = "https://logo.clearbit.com/redcross.org", WebsiteUrl = "https://redcross.org" },
                new Partner { Name = "Care International", LogoUrl = "https://logo.clearbit.com/care.org", WebsiteUrl = "https://care.org" },
                new Partner { Name = "Hope Foundation", LogoUrl = "https://logo.clearbit.com/savethechildren.org", WebsiteUrl = "https://savethechildren.org" }
            };

            if (!existingPartners.Any())
            {
                context.Partners.AddRange(partnersToSeed);
            }
            else
            {
                foreach (var partner in existingPartners)
                {
                    if (partner.LogoUrl != null && partner.LogoUrl.StartsWith("/images/"))
                    {
                        var matchingSeed = partnersToSeed.FirstOrDefault(p => p.Name == partner.Name);
                        if (matchingSeed != null)
                        {
                            partner.LogoUrl = matchingSeed.LogoUrl;
                        }
                    }
                }
            }
            await context.SaveChangesAsync();

            // Seed/Update NGOs
            var existingNGOs = await context.NGOs.ToListAsync();
            var ngosToSeed = new List<NGO>
            {
                new NGO
                {
                    Name = "Children's Hope Foundation",
                    Description = "Working towards better education and healthcare for children across the country.",
                    LogoUrl = "https://logo.clearbit.com/worldvision.org",
                    ContactInfo = "contact@childrenshope.org"
                },
                new NGO
                {
                    Name = "Women's Welfare Society",
                    Description = "Empowering women through education, skill training, and support programs.",
                    LogoUrl = "https://logo.clearbit.com/unwomen.org",
                    ContactInfo = "info@womenswelfare.org"
                }
            };

            if (!existingNGOs.Any())
            {
                context.NGOs.AddRange(ngosToSeed);
            }
            else
            {
                foreach (var ngo in existingNGOs)
                {
                    if (ngo.LogoUrl != null && ngo.LogoUrl.StartsWith("/images/"))
                    {
                        var matchingSeed = ngosToSeed.FirstOrDefault(n => n.Name == ngo.Name);
                        if (matchingSeed != null)
                        {
                            ngo.LogoUrl = matchingSeed.LogoUrl;
                        }
                    }
                }
            }
            await context.SaveChangesAsync();

            // Seed/Update Event Programs
            var existingPrograms = await context.EventPrograms.ToListAsync();
            var programsToSeed = new List<EventProgram>
            {
                new EventProgram
                {
                    Title = "Education for All",
                    Description = "A comprehensive program to provide free education to underprivileged children.",
                    StartDate = DateTime.Now.AddDays(10),
                    EndDate = DateTime.Now.AddDays(40),
                    ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?auto=format&fit=crop&q=80&w=800"
                },
                new EventProgram
                {
                    Title = "Health Care Camp",
                    Description = "Free medical checkups and treatment for elderly and needy people.",
                    StartDate = DateTime.Now.AddDays(15),
                    EndDate = DateTime.Now.AddDays(17),
                    ImageUrl = "https://images.unsplash.com/photo-1504813184591-0155e858cff2?auto=format&fit=crop&q=80&w=800"
                },
                new EventProgram
                {
                    Title = "Specially Challenged Children Support",
                    Description = "Providing therapy and educational support for specially challenged children.",
                    StartDate = DateTime.Now.AddDays(20),
                    EndDate = DateTime.Now.AddDays(90),
                    ImageUrl = "https://images.unsplash.com/photo-1508847154043-be5407fbedfa?auto=format&fit=crop&q=80&w=800"
                }
            };

            if (!existingPrograms.Any())
            {
                context.EventPrograms.AddRange(programsToSeed);
            }
            else
            {
                foreach (var program in existingPrograms)
                {
                    if (program.ImageUrl != null && program.ImageUrl.StartsWith("/images/"))
                    {
                        var matchingSeed = programsToSeed.FirstOrDefault(p => p.Title == program.Title);
                        if (matchingSeed != null)
                        {
                            program.ImageUrl = matchingSeed.ImageUrl;
                        }
                    }
                }
            }
            await context.SaveChangesAsync();
        }
    }
}
