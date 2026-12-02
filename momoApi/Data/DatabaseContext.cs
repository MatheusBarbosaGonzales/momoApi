using Microsoft.EntityFrameworkCore;
using momoApi.Model;

namespace momoApi.Data;

public class DatabaseContext : DbContext
{
    public virtual DbSet<UserModel> Users { get; set; }
    public virtual DbSet<BankAccountModel> BankAccounts { get; set; }
    public virtual DbSet<TransactionModel> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserModel>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.UserRole).IsRequired().HasConversion<string>();  
            entity.Property(e => e.Password).IsRequired();
            entity.Property(e => e.Name).IsRequired();
        });

        modelBuilder.Entity<BankAccountModel>(entity =>
        {
            entity.ToTable("BankAccounts");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.AccountOwner)
                .WithOne(c => c.BankAccount)
                .HasForeignKey<BankAccountModel>(c => c.OwnerId);
        });

        modelBuilder.Entity<TransactionModel>(entity =>
            {
                entity.ToTable("Transactions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TransactionType).IsRequired().HasConversion<string>();
                entity.Property(e => e.TransactionDate).HasColumnType("date");
                entity.HasOne(e => e.BankAccount)
                    .WithMany(t => t.Transactions)
                    .HasForeignKey(e => e.BankAccountId);
            });
    }

    public DatabaseContext(DbContextOptions options) :  base(options)
    {
    }
    public DatabaseContext()
    {
    }
}