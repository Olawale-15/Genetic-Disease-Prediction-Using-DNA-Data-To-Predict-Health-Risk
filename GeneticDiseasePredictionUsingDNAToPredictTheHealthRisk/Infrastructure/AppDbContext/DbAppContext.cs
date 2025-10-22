using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Application.Constant;
using GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using System.Security.Cryptography.X509Certificates;

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Infrastructure.AppDbContext
{
    public class DbAppContext:DbContext
    {
        public DbAppContext(DbContextOptions<DbAppContext> options) : base(options)
        {
            
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<DNASequence> DNASequences => Set<DNASequence>();
        public DbSet<PredictionResult> PredictionResults => Set<PredictionResult>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var userId = Guid.NewGuid();
            var patientId = Guid.NewGuid();
            var adminId = Guid.NewGuid();

            var admin = RoleConstant.Admin;
            var patient = RoleConstant.Patient;

            var userName = "Abdul-Qayyum";
            var email = "pakorichie@gmail.com";
            var passwordSalt = BCrypt.Net.BCrypt.GenerateSalt();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin", passwordSalt);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = userId,
                    Username = userName,
                    Email = email,
                    PasswordSalt = passwordSalt,
                    PasswordHash = passwordHash
                }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = adminId,
                    RoleName = admin
                },

                new Role
                {
                    Id = patientId,
                    RoleName = patient
                }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole
                {
                    Id = Guid.NewGuid(),
                    RoleId = adminId,
                    UserId = userId,
                }
             );

            base.OnModelCreating(modelBuilder); 
        }
    }
}
