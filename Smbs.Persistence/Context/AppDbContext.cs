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
        {optionsBuilder.UseSqlServer("Server=192.250.231.33;Database=millisoft_smbs;User Id=millisoft_smbs;Password=jHta2y@sRk6!Gq8p;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole
                {
                    UserRoleId = 1,
                    UserRoleName = "Admin"
                }, new UserRole
                {
                    UserRoleId = 2,
                    UserRoleName = "Trainer"
                },
                new UserRole
                {
                    UserRoleId = 3,
                    UserRoleName = "Student"
                });
        }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<Advice> Advices { get; set; }
        public DbSet<Applyment> Applyments { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogModule> BlogModules { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<HeroSection> HeroSections { get; set; }
        public DbSet<Student> Certificates { get; set; }
        public DbSet<LandingPage> LandingPages { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MissionAndVision> MissionAndVisions { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<ProgramDownloading> ProgramDownloadings { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainingProgram> TrainingPrograms { get; set; }
        public DbSet<Training> Trainings { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


    }
}
