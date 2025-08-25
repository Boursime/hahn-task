using Hahn.CleanArch.Application.Common.Interfaces;
using Hahn.CleanArch.Domain.Common; // <-- adapte le namespace où est DomainEventBase
using Hahn.CleanArch.Domain.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Hahn.CleanArch.Infrastructure.Persistence
{
    public class AppDbContext : DbContext, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TodoTask> TodoTasks => Set<TodoTask>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1) Ne pas mapper la hiérarchie des Domain Events
            modelBuilder.Ignore<DomainEventBase>();

            // 2) Ignorer la propriété qui stocke les événements sur tes entités (si présente)
            //    Remplace "DomainEvents" par le vrai nom de la propriété si différent.
            modelBuilder.Entity<TodoTask>().Ignore(e => e.DomainEvents);
        }
    }
}
