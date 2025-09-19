using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Models
{
    internal class SalesContext :  DbContext
    {
        public DbSet<Sale> sales {  get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Store> stores { get; set; }
        public DbSet<Customer> customers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=SalesContext;" +
                "Integrated Security=True;" +
                "Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Sale>()
            .HasOne(S => S.Product)
            .WithMany(P => P.Sales)
            .HasForeignKey(S => S.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Sale>()
            .HasOne(S => S.Customer)
            .WithMany(C => C.Sales)
            .HasForeignKey(S => S.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Sale>()
            .HasOne(S => S.Store)
            .WithMany(Sa =>Sa.Sales)
            .HasForeignKey(S =>S.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>()
            .Property(p => p.Description)
            .HasDefaultValue("no description");
            modelBuilder.Entity<Sale>()
                .Property(S => S.Date)
                .HasDefaultValueSql("GETDATE()");


           
        }
    }
}
