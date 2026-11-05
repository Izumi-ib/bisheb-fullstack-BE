using Bisheb.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Bisheb.Tests.Unit;

public static class TestDbContextFactory
{
    public static BishebDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<BishebDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BishebDbContext(options);
    }
}
