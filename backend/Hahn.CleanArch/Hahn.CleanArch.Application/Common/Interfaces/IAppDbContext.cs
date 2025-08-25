using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hahn.CleanArch.Domain.Tasks;

namespace Hahn.CleanArch.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<TodoTask> TodoTasks { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
