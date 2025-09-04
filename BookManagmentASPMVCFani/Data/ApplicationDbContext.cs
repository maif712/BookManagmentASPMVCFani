using BookManagmentASPMVCFani.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookManagmentASPMVCFani.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Books> Books { get; set; }
    }
}
