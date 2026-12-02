using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Infrastructure.Persistence.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;

    public ReservationRepository(ApplicationDbContext context) => _context = context;

    public Task<Reservation?> GetReservationWithDetailsAsync(Guid id) =>
        _context.Reservations
            .Include(reservation => reservation.User)
            .Include(reservation => reservation.Room)
            .FirstOrDefaultAsync(reservation => reservation.Id == id);

    public async Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime start, DateTime end)
    {
        var hasOverlap = await _context.Reservations.AnyAsync(reservation =>
            reservation.RoomId == roomId &&
            reservation.Status != ReservationStatus.Cancelled &&
            reservation.CheckInDate < end &&
            reservation.CheckOutDate > start);

        return !hasOverlap;
    }

    public async Task AddAsync(Reservation reservation)
    {
        await _context.Reservations.AddAsync(reservation);
        await _context.SaveChangesAsync();
    }

    public Task<List<Reservation>> GetAllAsync() =>
        _context.Reservations.AsNoTracking().ToListAsync();
}
