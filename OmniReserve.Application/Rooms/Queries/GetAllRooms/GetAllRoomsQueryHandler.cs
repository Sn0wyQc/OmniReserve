using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<Room>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IDistributedCache _cache;
    private const string CACHE_KEY = "rooms_catalog";

    public GetAllRoomsQueryHandler(IRoomRepository roomRepository, IDistributedCache cache)
    {
        _roomRepository = roomRepository;
        _cache = cache;
    }

    public async Task<List<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        var cachedData = await _cache.GetStringAsync(CACHE_KEY, cancellationToken);

        if (!string.IsNullOrEmpty(cachedData))
        {
            return JsonSerializer.Deserialize<List<Room>>(cachedData)!;
        }

        var rooms = await _roomRepository.GetAllAsync(cancellationToken);

        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        var serializedRooms = JsonSerializer.Serialize(rooms);
        await _cache.SetStringAsync(CACHE_KEY, serializedRooms, cacheOptions, cancellationToken);

        return rooms;
    }
}
