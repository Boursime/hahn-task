using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text;
using System.Threading.Tasks;

namespace Hahn.CleanArch.Infrastructure.Persistence
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // 👉 Forçage LocalDB. Change seulement le nom de la base si tu veux.
            var cs = @"Server=np:\\.\pipe\LOCALDB#701A8F41\tsql\query;Database=HahnCleanArchDb;
                       Trusted_Connection=True;MultipleActiveResultSets=true";

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(cs)
                .Options;

            return new AppDbContext(options);
        }
    }
}