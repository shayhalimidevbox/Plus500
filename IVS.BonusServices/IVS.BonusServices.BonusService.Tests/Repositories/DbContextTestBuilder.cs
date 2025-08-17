using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace IVS.BonusService.Tests.Repositories
{
    public static class DbContextTestBuilder
    {
        public static T CreateContextForSqLite<T>() where T : DbContext
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var option = new DbContextOptionsBuilder<T>()
                .UseSqlite(connection).Options;

            var context = (T)Activator.CreateInstance(typeof(T), args: option)!;
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
        }
    }
}
