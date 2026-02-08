using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Entities
{
    public class ApplicationDbContext  : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Person> Persons { get; set; }
        public virtual DbSet<Country> Countries { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");
       
            modelBuilder.Entity<Country>().HasData(new Country()
            {
                CountryId = Guid.Parse("b1c8c3e1-9b6a-4a51-b0a9-9b4b8b6f4e01"),
                CountryName = "Egypt"
            });

            modelBuilder.Entity<Person>().HasData(new Person()
            {
                PersonID = Guid.Parse("2B898E68-0C76-4203-B94D-2A6B9EF6631F"),
                PersonName =  "Omar Mahmoud",
                DateOfBirth = DateTime.Parse("1996-05-12T00:00:00"),
                Age =  29,
                Email =  "omar.mahmoud@example.com",
                Mobile=  "+201012345678",
                CountryID = Guid.Parse("b1c8c3e1-9b6a-4a51-b0a9-9b4b8b6f4e01")
            });

        }
    }
}
