using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Infrastructure.Context
{
    public class LMSContext(DbContextOptions<LMSContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            SeedRoleData(modelBuilder);

            modelBuilder.Entity<Member>()
                .HasOne(m => m.User)
                .WithOne(u => u.Member)
                .HasForeignKey<Member>(m => m.UserId);

            modelBuilder.Entity<Member>()
               .HasIndex(m => m.MembershipNumber)
               .IsUnique();

            modelBuilder.Entity<Librarian>()
                .HasOne(l => l.User)
                .WithOne(u => u.Librarian)
                .HasForeignKey<Librarian>(l => l.UserId);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

        }
        private void SeedRoleData(ModelBuilder modelBuilder)
        {
            var roles = new List<Role>
            {
                new Role
                {
                    Id = new Guid("a45c9e02-1f0b-4e57-b3d8-9b77b4a302be"),
                    Name = "Member",
                    Description = "Members of the Library",
                    DateCreated = DateTime.SpecifyKind(new DateTime(2026, 03, 28), DateTimeKind.Utc),
                },
                new Role
                {
                    Id = new Guid("6e3d4978-dcb0-42ea-9c48-7f6209d4a871"),
                    Name = "Librarian",
                    Description = "Manages Library",
                    DateCreated = DateTime.SpecifyKind(new DateTime(2026, 03, 28), DateTimeKind.Utc),
                },


            };

            modelBuilder.Entity<Role>().HasData(roles);
        }


        public DbSet<Book> Books => Set<Book>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Librarian> Librarians => Set<Librarian>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<Member> Members => Set<Member>();
    }
}
