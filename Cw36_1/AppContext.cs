using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Cw36_1
{
    internal class AppContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StudentsDb;Trusted_Connection=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(s =>
            {
                s.HasKey(e => e.Id);
                s.Property(e => e.Name).IsRequired().HasMaxLength(50);
                s.Property(e => e.Grade).IsRequired().HasColumnType("decimal(3,1)");
                s.HasIndex(e => e.Email).IsUnique();

                s.Property(e => e.Id).ValueGeneratedOnAdd();
                s.Property(e => e.EnrollmentDate).HasDefaultValueSql("GETDATE()");
            });
            modelBuilder.Entity<Product>(s => {
                s.Property(e => e.Id).ValueGeneratedOnAdd();
                s.ToTable("ProductsTable");
                s.Property(e => e.Price).HasColumnType("decimal(10,2)");
                s.HasIndex(e => e.Name).IsUnique();
                s.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });
            modelBuilder.Entity<Category>(s => {
                s.Property(e => e.Id).ValueGeneratedOnAdd();
                s.HasIndex(e => e.Title).IsUnique();
            });
            modelBuilder.Entity<Order>(s => {
                s.Property(e => e.Id).ValueGeneratedOnAdd();
                s.Property(e => e.TotalAmount).IsRequired();
                s.Property(e => e.OrderDate).HasDefaultValueSql("GETDATE()");
            });
        }
    }
}