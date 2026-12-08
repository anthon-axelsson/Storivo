using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Storivo.Core.Entities;
using Storivo.Infrastructure.Configurations;

namespace Storivo.Infrastructure.Data
{
    public class StorivoDbContext : DbContext
    {
        public StorivoDbContext(
            DbContextOptions<StorivoDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProductConfiguration());
        }
    }
}