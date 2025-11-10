using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SupportTickets.API.Entities;
using SupportTickets.Domain.Common;
using SupportTickets.Domain.Entities;
using System.Net.Sockets;

namespace SupportTickets.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Technical> Technicians => Set<Technical>();
        public DbSet<Operator> Operators => Set<Operator>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Renomear tabelas Identity (opcional — deixe se quiser mais limpo)
            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<IdentityRole<Guid>>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

            // Conversões para MAIÚSCULO (somente campos desejados)
            builder.Entity<Customer>().Property(c => c.Name).HasConversion(StringConversions.ToUpper);
            builder.Entity<Customer>().Property(c => c.Email).HasConversion(StringConversions.ToUpper);
            builder.Entity<Technical>().Property(t => t.Name).HasConversion(StringConversions.ToUpper);
            builder.Entity<Technical>().Property(t => t.Email).HasConversion(StringConversions.ToUpper);
            builder.Entity<Operator>().Property(o => o.Name).HasConversion(StringConversions.ToUpper);
            builder.Entity<Operator>().Property(o => o.Email).HasConversion(StringConversions.ToUpper);
            builder.Entity<Ticket>().Property(t => t.Title).HasConversion(StringConversions.ToUpper);

            // Índices únicos
            builder.Entity<Customer>().HasIndex(c => c.Email).IsUnique();
            builder.Entity<Technical>().HasIndex(t => t.Email).IsUnique();
            builder.Entity<Operator>().HasIndex(o => o.Email).IsUnique();
            builder.Entity<ApplicationUser>().HasIndex(u => u.Email).IsUnique();

            // Relacionamentos (sem cascata destrutiva)
            builder.Entity<Ticket>()
                .HasOne(t => t.Customer)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ticket>()
                .HasOne(t => t.Technical)
                .WithMany(t => t.Tickets)
                .HasForeignKey(t => t.TechnicalId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}