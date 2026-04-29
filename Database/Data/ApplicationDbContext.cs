using Database.Models;
using Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Database.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUser;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ICurrentUserService currentUser)
            : base(options)
        {
            _currentUser = currentUser;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Company)
                .WithMany()
                .HasForeignKey(u => u.CompId);

            modelBuilder.Entity<Company>()
                .HasQueryFilter(x => _currentUser.GetCompId() == 0 || x.Id == _currentUser.GetCompId());

            modelBuilder.Entity<Customer>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<Product>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<Invoice>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<InvoiceItem>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<Bill>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<BillInfo>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<User>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());

            modelBuilder.Entity<Client>()
                .HasQueryFilter(x => _currentUser.IsAuthenticated() && x.CompId == _currentUser.GetCompId());
        }

        public override int SaveChanges()
        {
            SetCompId();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SetCompId();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void SetCompId()
        {
            var compId = _currentUser.GetCompId();

            if (compId <= 0) return;

            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added);

            foreach (var entry in entries)
            {
                if (entry.Properties.Any(p => p.Metadata.Name == "CompId"))
                {
                    entry.Property("CompId").CurrentValue = compId;
                }
            }
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<InvoiceItem> InvoicesItems { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<BillInfo> BillInfos { get; set; }
    }
}

