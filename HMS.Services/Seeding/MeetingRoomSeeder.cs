using HMS.Data.ApplicationContext;
using HMS.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMS.Services.Seeding;

public sealed class MeetingRoomSeeder
{
    private readonly HMSDbContext _db;

    public MeetingRoomSeeder(HMSDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _db.Rooms.AnyAsync(cancellationToken))
            return;

        _db.Rooms.AddRange(
            new Room { Name = "Atlas", Capacity = 4, Floor = 1 },
            new Room { Name = "Cedar", Capacity = 8, Floor = 1 },
            new Room { Name = "Orion", Capacity = 12, Floor = 2 },
            new Room { Name = "Summit", Capacity = 16, Floor = 2 },
            new Room { Name = "Harbor", Capacity = 24, Floor = 3 });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
