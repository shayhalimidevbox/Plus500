using IVS.BonusServices.BonusService.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IVS.BonusServices.BonusService.Extensions;

public static class BonusDbContextExtensions
{
    public static async Task CompleteAsync(this BonusDbContext dbContext, CancellationToken token)
    {
        await dbContext.SaveChangesAsync(token);
        dbContext.ChangeTracker.Clear();
    }
}