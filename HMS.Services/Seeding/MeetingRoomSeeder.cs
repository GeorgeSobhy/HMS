using HMS.Services.MeetingRooms;
using HMS.Services.MeetingRooms.Models;
using Microsoft.EntityFrameworkCore;

namespace HMS.Services.Seeding;

public sealed class MeetingRoomSeeder
{
    private readonly MeetingRoomsDbContext _db;

    public MeetingRoomSeeder(MeetingRoomsDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _db.Rooms.AnyAsync(cancellationToken))
            return;

        _db.Rooms.AddRange(
            new MeetingRoom { Name = "Atlas", Capacity = 4, Floor = 1 },
            new MeetingRoom { Name = "Cedar", Capacity = 8, Floor = 1 },
            new MeetingRoom { Name = "Orion", Capacity = 12, Floor = 2 },
            new MeetingRoom { Name = "Summit", Capacity = 16, Floor = 2 },
            new MeetingRoom { Name = "Harbor", Capacity = 24, Floor = 3 });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
