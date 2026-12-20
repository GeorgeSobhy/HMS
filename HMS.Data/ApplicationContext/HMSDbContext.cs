using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HMS.Entities.Entities;
using HMS.Entities.Identity;
using System.Reflection.Emit;
using HMS.Entities.BluePrint;




namespace HMS.Data.ApplicationContext
{
    public class HMSDbContext : IdentityDbContext<ApplicationUser>
    {
        public HMSDbContext(DbContextOptions<HMSDbContext> options)
            : base(options)
        {
        }


        public DbSet<AppFile> AppFiles { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<AppBooking> Booking { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            builder.Entity<AppFile>().HasQueryFilter(i => !i.IsDeleted);
            builder.Entity<AppFile>().ToTable("Files");
            builder.Entity<AppFile>().Ignore(file => file.Entity);


            
            

        } 
    }
}
