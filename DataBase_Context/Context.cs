using ClubManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubManagementSystem.DataBase_Context
{
    public class Context: DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }
        public DbSet<Activityy> Activities { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}
