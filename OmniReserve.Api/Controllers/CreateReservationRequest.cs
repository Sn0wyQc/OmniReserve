namespace OmniReserve.Api.Controllers;

public sealed record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate);
