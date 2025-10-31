using catchupplatform.Shared.Domain.Repositories;
using catchupplatform.Shared.Infrastructure.EFC.Configuration;

namespace catchupplatform.Shared.Infrastructure.EFC.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
}