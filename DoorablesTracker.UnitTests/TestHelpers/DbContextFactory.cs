using DoorablesApi.Data;
using Microsoft.EntityFrameworkCore;

namespace DoorablesTracker.UnitTests.TestHelpers;

public static class DbContextFactory
{
    // A fresh, uniquely-named in-memory database per call keeps tests isolated from each other.
    public static DoorablesDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<DoorablesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DoorablesDbContext(options);
    }
}
