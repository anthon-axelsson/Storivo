using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Storivo.Infrastructure.Data
{
    public class StorivoDbContext : DbContext
    {
        public StorivoDbContext(
            DbContextOptions<StorivoDbContext> options) 
            : base(options)
        {
            
        }
    }
}