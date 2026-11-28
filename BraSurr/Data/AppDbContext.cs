using BraSurr.Models;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Data;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Reply> Replies { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public AppDbContext()
    {
    }
}