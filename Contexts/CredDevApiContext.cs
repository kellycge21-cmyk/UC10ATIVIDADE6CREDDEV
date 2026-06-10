using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CredDev.Api.Models;

namespace CredDev.Api.Contexts
{
    public class CredDevApiContext : DbContext
    {
        public CredDevApiContext(DbContextOptions<CredDevApiContext> options) : base(options)
        {
        }

        public DbSet<Cartao> Cartoes { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Fatura> Faturas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cartao>()
                .HasOne(c => c.Cliente)
                .WithMany(cl => cl.Cartoes)
                .HasForeignKey(c => c.ClienteId);

            modelBuilder.Entity<Fatura>()
                .HasOne(f => f.Cliente) 
                .WithMany(cl => cl.Faturas)
                .HasForeignKey(f => f.ClienteId);
        }
    }
}