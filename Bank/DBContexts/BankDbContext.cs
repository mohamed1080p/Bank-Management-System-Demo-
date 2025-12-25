using Bank.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank.DBContexts
{
    internal class BankDbContext :DbContext
    {
        public BankDbContext():base()
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-FTT9V2R;Database=BankDb;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(a => a.Id).UseIdentityColumn(10, 10);
            modelBuilder.Entity<User>()
                .Property(a => a.Password).HasMaxLength(4);
            /////////////////////////////////////////////////////////////////

            modelBuilder.Entity<Transaction>()
                .Property(a => a.Time).HasComputedColumnSql("GETDATE()");
            modelBuilder.Entity<Transaction>()
                .HasOne(a => a.Sender)
                .WithMany(a => a.SentTransactions)
                .HasForeignKey(a => a.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Transaction>()
                .HasOne(a => a.Receiver)
                .WithMany(a => a.ReceivedTransactions)
                .HasForeignKey(a => a.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
