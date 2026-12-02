using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Infrastructure.Persistence.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;

    public RoomRepository(ApplicationDbContext context) => _context = context;

    public async Task AddAsync(Room room)
    {
        await _context.Rooms.AddAsync(room);
        await _context.SaveChangesAsync();
    }

    public Task<Room?> GetByIdAsync(Guid id) =>
        _context.Rooms.FirstOrDefaultAsync(room => room.Id == id);

    public Task<Room?> SearchByNumberAsync(string roomNumber) =>
        _context.Rooms.FirstOrDefaultAsync(room => room.RoomNumber == roomNumber);

    public Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Rooms.AsNoTracking().ToListAsync(cancellationToken);

    public Task<List<Room>> GetRoomsByTypeRawAsync(string roomType) =>
        _context.Rooms
            .FromSql($"SELECT * FROM \"Rooms\" WHERE \"Type\" = {roomType}")
            .ToListAsync();
}
