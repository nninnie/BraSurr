using BraSurr.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Data;

// IdentityDbContext lägger till tabellerna för användare och roller.
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Reply> Replies { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Om en användare tas bort ligger inläggen kvar, men utan författare.
        builder.Entity<Subject>()
            .HasOne(s => s.Author).WithMany(u => u.Subjects)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Reply>()
            .HasOne(r => r.Author).WithMany(u => u.Replies)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
