using Microsoft.EntityFrameworkCore;
using Smbs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smbs.Persistence.Context
{
    public class AppDbContext:DbContext
    {
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {optionsBuilder.UseSqlServer("Server=DESKTOP-MFDQNKF\\SQLEXPRESS;Database=SmbsDb;Trusted_Connection=True;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Advice> Advices { get; set; }
        public DbSet<Applyment> Applyments { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<HeroSection> HeroSections { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<LandingPage> LandingPages { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MissionAndVision> MissionAndVisions { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<ProgramDownloading> ProgramDownloadings { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Training> Trainings { get; set; }
 

    }
}
