using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain;

namespace OmniReserve.Application.Reservations.Commands.CreateReservation;

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, Guid>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IRoomRepository _roomRepository;

    public CreateReservationCommandHandler(
        IReservationRepository reservationRepository,
        IRoomRepository roomRepository)
    {
        _reservationRepository = reservationRepository;
        _roomRepository = roomRepository;
    }

    public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        if (request.StartDate >= request.EndDate)
            throw new InvalidReservationDatesException();

        var isAvailable = await _reservationRepository.IsRoomAvailableAsync(
            request.RoomId, request.StartDate, request.EndDate);

        if (!isAvailable)
            throw new RoomNotAvailableException(request.RoomId.ToString());

        var room = await _roomRepository.GetByIdAsync(request.RoomId);
        if (room is null)
            throw new KeyNotFoundException("Habitación no encontrada.");

        var nights = (request.EndDate.Date - request.StartDate.Date).Days;
        var totalPrice = room.PricePerNight * nights;
        var reservation = new Reservation(
            request.UserId, request.RoomId, request.StartDate, request.EndDate, totalPrice);

        await _reservationRepository.AddAsync(reservation);
        return reservation.Id;
    }
}
