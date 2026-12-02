using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public sealed class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<Room>>
{
    private readonly IRoomRepository _roomRepository;

    public GetAllRoomsQueryHandler(IRoomRepository roomRepository) => _roomRepository = roomRepository;

    public Task<List<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken) =>
        _roomRepository.GetAllAsync(cancellationToken);
}
